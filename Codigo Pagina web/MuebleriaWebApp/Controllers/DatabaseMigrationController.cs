
using System.Data;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Npgsql;
using NpgsqlTypes;

namespace MuebleriaWebApp.Controllers
{
    public class DatabaseMigrationController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public DatabaseMigrationController(
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
        }

        private sealed record PgColumn(
            string Name,
            string UdtName,
            string DataType,
            bool Nullable,
            bool HasDefault,
            bool IsIdentity,
            string IdentityGeneration,
            string Generated);

        private sealed record ForeignKey(
            string Table,
            string Name,
            string Definition);

        [HttpGet]
        public IActionResult Index()
        {
            if (!IsLocalDevelopment())
                return NotFound();

            return View("~/Views/NewFolder/Index.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Migrate()
        {
            if (!IsLocalDevelopment())
                return NotFound();

            var sqlConnectionString =
                _configuration.GetConnectionString("DefaultConnection");

            var pgConnectionString =
                _configuration.GetConnectionString("PostgreSQLConnection");

            if (string.IsNullOrWhiteSpace(sqlConnectionString) ||
                string.IsNullOrWhiteSpace(pgConnectionString))
            {
                return BadRequest("Faltan las cadenas de conexión.");
            }

            var report = new List<string>();
            NpgsqlTransaction? transaction = null;

            try
            {
                await using var sql = new SqlConnection(sqlConnectionString);
                await using var pg = new NpgsqlConnection(pgConnectionString);

                await sql.OpenAsync();
                await pg.OpenAsync();

                transaction = await pg.BeginTransactionAsync(
                    IsolationLevel.Serializable);

                // 1. Obtener las tablas de SQL Server.
                var tables = await GetSqlTablesAsync(sql);

                if (tables.Count != 53)
                {
                    throw new Exception(
                        $"Se esperaban 53 tablas, pero se encontraron {tables.Count}.");
                }

                // 2. Verificar que PostgreSQL esté vacío.
                foreach (var table in tables)
                {
                    var countSql =
                        $"SELECT COUNT(*) FROM dbo.{QuotePg(table)};";

                    await using var countCommand =
                        new NpgsqlCommand(countSql, pg, transaction);

                    var count = Convert.ToInt64(
                        await countCommand.ExecuteScalarAsync());

                    if (count != 0)
                    {
                        throw new Exception(
                            $"La tabla {table} contiene {count} registros. " +
                            "No se realizará la migración.");
                    }
                }

                report.Add("PostgreSQL está vacío.");

                // 3. Obtener las claves foráneas.
                var foreignKeys = await GetForeignKeysAsync(
                    pg, transaction);

                // 4. Eliminar temporalmente las claves foráneas.
                foreach (var fk in foreignKeys)
                {
                    var dropSql =
                        $"ALTER TABLE dbo.{QuotePg(fk.Table)} " +
                        $"DROP CONSTRAINT {QuotePg(fk.Name)};";

                    await using var command =
                        new NpgsqlCommand(dropSql, pg, transaction);

                    await command.ExecuteNonQueryAsync();
                }

                report.Add(
                    $"Se retiraron temporalmente {foreignKeys.Count} claves foráneas.");

                // 5. Copiar todas las tablas.
                long totalRecords = 0;

                foreach (var table in tables)
                {
                    var sqlColumns = await GetSqlColumnsAsync(sql, table);

                    var pgColumns = await GetPgColumnsAsync(
                        pg, transaction, table);

                    var sourceNames = new HashSet<string>(
                        sqlColumns,
                        StringComparer.OrdinalIgnoreCase);

                    // Validar columnas obligatorias.
                    foreach (var column in pgColumns)
                    {
                        if (column.Generated == "ALWAYS")
                            continue;

                        if (!sourceNames.Contains(column.Name) &&
                            !column.Nullable &&
                            !column.HasDefault &&
                            !column.IsIdentity)
                        {
                            throw new Exception(
                                $"La columna obligatoria {table}.{column.Name} " +
                                "no existe en SQL Server.");
                        }
                    }

                    // Seleccionar columnas compatibles por nombre.
                    var selectedColumns = pgColumns
                        .Where(c =>
                            c.Generated != "ALWAYS" &&
                            sourceNames.Contains(c.Name))
                        .ToList();

                    if (selectedColumns.Count == 0)
                    {
                        throw new Exception(
                            $"No se encontraron columnas compatibles en {table}.");
                    }

                    var columnList = string.Join(
                        ", ",
                        selectedColumns.Select(c => QuotePg(c.Name)));

                    var parameterList = string.Join(
                        ", ",
                        selectedColumns.Select((c, i) => $"@p{i}"));

                    bool hasAlwaysIdentity = selectedColumns.Any(
                        c => c.IsIdentity &&
                             c.IdentityGeneration == "ALWAYS");

                    var overrideClause = hasAlwaysIdentity
                        ? " OVERRIDING SYSTEM VALUE"
                        : "";

                    var insertSql =
                        $"INSERT INTO dbo.{QuotePg(table)} " +
                        $"({columnList}){overrideClause} " +
                        $"VALUES ({parameterList});";

                    var selectColumns = string.Join(
                        ", ",
                        selectedColumns.Select(
                            c => QuoteSql(c.Name)));

                    var selectSql =
                        $"SELECT {selectColumns} " +
                        $"FROM [dbo].{QuoteSql(table)};";

                    await using var selectCommand =
                        new SqlCommand(selectSql, sql);

                    await using var reader =
                        await selectCommand.ExecuteReaderAsync();

                    await using var insertCommand =
                        new NpgsqlCommand(insertSql, pg, transaction);

                    // Crear parámetros tipados.
                    for (int i = 0; i < selectedColumns.Count; i++)
                    {
                        var column = selectedColumns[i];

                        var parameter = new NpgsqlParameter
                        {
                            ParameterName = $"p{i}",
                            Value = DBNull.Value
                        };

                        if (TryGetNpgsqlType(
                            column.UdtName, out var npgsqlType))
                        {
                            parameter.NpgsqlDbType = npgsqlType;
                        }
                        else
                        {
                            parameter.DataTypeName = column.UdtName;
                        }

                        insertCommand.Parameters.Add(parameter);
                    }

                    long tableRecords = 0;

                    while (await reader.ReadAsync())
                    {
                        for (int i = 0; i < selectedColumns.Count; i++)
                        {
                            var value = reader.GetValue(i);

                            // CAMBIO: convertir DateTimeOffset a UTC.
                            if (value is DateTimeOffset dateTimeOffset)
                            {
                                value = dateTimeOffset.ToUniversalTime();
                            }

                            insertCommand.Parameters[i].Value =
                                value == DBNull.Value
                                    ? DBNull.Value
                                    : value;
                        }

                        await insertCommand.ExecuteNonQueryAsync();
                        tableRecords++;
                    }

                    totalRecords += tableRecords;

                    report.Add($"{table}: {tableRecords} registros.");
                }

                // 6. Restaurar las claves foráneas.
                foreach (var fk in foreignKeys)
                {
                    var addSql =
                        $"ALTER TABLE dbo.{QuotePg(fk.Table)} " +
                        $"ADD CONSTRAINT {QuotePg(fk.Name)} " +
                        $"{fk.Definition};";

                    await using var command =
                        new NpgsqlCommand(addSql, pg, transaction);

                    await command.ExecuteNonQueryAsync();
                }

                report.Add(
                    $"Se restauraron y validaron {foreignKeys.Count} claves foráneas.");

                // 7. Ajustar secuencias de columnas identity.
                await ResetIdentitySequencesAsync(pg, transaction);

                // 8. Confirmar transacción.
                await transaction.CommitAsync();

                report.Add("");
                report.Add("MIGRACIÓN COMPLETADA.");
                report.Add($"Tablas migradas: {tables.Count}");
                report.Add($"Registros transferidos: {totalRecords}");

                return Content(
                    string.Join(Environment.NewLine, report),
                    "text/plain");
            }
            catch (Exception ex)
            {
                if (transaction != null)
                {
                    try
                    {
                        await transaction.RollbackAsync();
                    }
                    catch
                    {
                        // La conexión podría haberse perdido.
                    }
                }

                return StatusCode(
                    500,
                    "MIGRACIÓN CANCELADA. " +
                    "Se intentó revertir la transacción." +
                    Environment.NewLine +
                    ex.Message);
            }
            finally
            {
                if (transaction != null)
                    await transaction.DisposeAsync();
            }
        }

        private bool IsLocalDevelopment()
        {
            var ip = HttpContext.Connection.RemoteIpAddress;

            return _environment.IsDevelopment()
                   && ip != null
                   && IPAddress.IsLoopback(ip);
        }

        private static string QuotePg(string identifier)
        {
            return "\"" + identifier.Replace("\"", "\"\"") + "\"";
        }

        private static string QuoteSql(string identifier)
        {
            return "[" + identifier.Replace("]", "]]") + "]";
        }

        private static async Task<List<string>> GetSqlTablesAsync(
            SqlConnection sql)
        {
            const string query = @"
                SELECT t.name
                FROM sys.tables t
                INNER JOIN sys.schemas s
                    ON t.schema_id = s.schema_id
                WHERE s.name = 'dbo'
                  AND t.name <> 'sysdiagrams'
                ORDER BY t.name;";

            var tables = new List<string>();

            await using var command = new SqlCommand(query, sql);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                tables.Add(reader.GetString(0));

            return tables;
        }

        private static async Task<List<string>> GetSqlColumnsAsync(
            SqlConnection sql,
            string table)
        {
            const string query = @"
                SELECT c.name
                FROM sys.columns c
                INNER JOIN sys.tables t
                    ON c.object_id = t.object_id
                INNER JOIN sys.schemas s
                    ON t.schema_id = s.schema_id
                WHERE s.name = 'dbo'
                  AND t.name = @table
                  AND c.is_computed = 0
                  AND c.system_type_id <> 189
                  AND c.is_hidden = 0
                ORDER BY c.column_id;";

            var columns = new List<string>();

            await using var command = new SqlCommand(query, sql);
            command.Parameters.AddWithValue("@table", table);

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                columns.Add(reader.GetString(0));

            return columns;
        }

        private static async Task<List<PgColumn>> GetPgColumnsAsync(
            NpgsqlConnection pg,
            NpgsqlTransaction transaction,
            string table)
        {
            const string query = @"
                SELECT
                    column_name,
                    udt_name,
                    data_type,
                    is_nullable,
                    column_default,
                    is_identity,
                    identity_generation,
                    is_generated
                FROM information_schema.columns
                WHERE table_schema = 'dbo'
                  AND table_name = @table
                ORDER BY ordinal_position;";

            var columns = new List<PgColumn>();

            await using var command =
                new NpgsqlCommand(query, pg, transaction);

            command.Parameters.AddWithValue("table", table);

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                columns.Add(new PgColumn(
                    reader.GetString(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3) == "YES",
                    !reader.IsDBNull(4),
                    reader.GetString(5) == "YES",
                    reader.IsDBNull(6) ? "" : reader.GetString(6),
                    reader.GetString(7)
                ));
            }

            return columns;
        }

        private static async Task<List<ForeignKey>> GetForeignKeysAsync(
            NpgsqlConnection pg,
            NpgsqlTransaction transaction)
        {
            const string query = @"
                SELECT
                    t.relname,
                    c.conname,
                    pg_get_constraintdef(c.oid)
                FROM pg_constraint c
                INNER JOIN pg_class t
                    ON t.oid = c.conrelid
                INNER JOIN pg_namespace n
                    ON n.oid = t.relnamespace
                WHERE c.contype = 'f'
                  AND n.nspname = 'dbo'
                ORDER BY t.relname, c.conname;";

            var result = new List<ForeignKey>();

            await using var command =
                new NpgsqlCommand(query, pg, transaction);

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(new ForeignKey(
                    reader.GetString(0),
                    reader.GetString(1),
                    reader.GetString(2)
                ));
            }

            return result;
        }

        private static bool TryGetNpgsqlType(
            string udtName,
            out NpgsqlDbType type)
        {
            type = udtName switch
            {
                "int2" => NpgsqlDbType.Smallint,
                "int4" => NpgsqlDbType.Integer,
                "int8" => NpgsqlDbType.Bigint,
                "numeric" => NpgsqlDbType.Numeric,
                "float4" => NpgsqlDbType.Real,
                "float8" => NpgsqlDbType.Double,
                "bool" => NpgsqlDbType.Boolean,
                "varchar" => NpgsqlDbType.Varchar,
                "bpchar" => NpgsqlDbType.Varchar,
                "text" => NpgsqlDbType.Text,
                "date" => NpgsqlDbType.Date,
                "timestamp" => NpgsqlDbType.Timestamp,
                "timestamptz" => NpgsqlDbType.TimestampTz,
                "time" => NpgsqlDbType.Time,
                "timetz" => NpgsqlDbType.TimeTz,
                "uuid" => NpgsqlDbType.Uuid,
                "bytea" => NpgsqlDbType.Bytea,
                "json" => NpgsqlDbType.Json,
                "jsonb" => NpgsqlDbType.Jsonb,
                "interval" => NpgsqlDbType.Interval,
                _ => (NpgsqlDbType)(-1)
            };

            return (int)type != -1;
        }

        private static async Task ResetIdentitySequencesAsync(
            NpgsqlConnection pg,
            NpgsqlTransaction transaction)
        {
            const string query = @"
                SELECT table_name, column_name
                FROM information_schema.columns
                WHERE table_schema = 'dbo'
                  AND is_identity = 'YES'
                ORDER BY table_name, ordinal_position;";

            var identities = new List<(string Table, string Column)>();

            await using (var command =
                new NpgsqlCommand(query, pg, transaction))
            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    identities.Add((
                        reader.GetString(0),
                        reader.GetString(1)
                    ));
                }
            }

            foreach (var identity in identities)
            {
                var table = QuotePg(identity.Table);
                var column = QuotePg(identity.Column);

                var qualifiedTable = $"dbo.{table}";

                var resetSql = $@"
                    SELECT setval(
                        pg_get_serial_sequence(@qualifiedTable, @columnName),
                        COALESCE(
                            MAX({column}),
                            (
                                SELECT seqstart
                                FROM pg_sequence
                                WHERE seqrelid =
                                    pg_get_serial_sequence(
                                        @qualifiedTable,
                                        @columnName
                                    )::regclass
                            )
                        ),
                        COUNT(*) > 0
                    )
                    FROM dbo.{table};";

                await using var command =
                    new NpgsqlCommand(resetSql, pg, transaction);

                command.Parameters.AddWithValue(
                    "qualifiedTable", qualifiedTable);

                command.Parameters.AddWithValue(
                    "columnName", identity.Column);

                await command.ExecuteScalarAsync();
            }
        }
    }
}
