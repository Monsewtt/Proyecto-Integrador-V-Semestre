
namespace MuebleriaWebApp.Services
{
    public class DatabaseProviderService
    {
        private readonly object _lock = new();
        private string _provider = "SqlServer";

        public string CurrentProvider
        {
            get
            {
                lock (_lock)
                {
                    return _provider;
                }
            }
        }

        public void SetProvider(string provider)
        {
            if (provider != "SqlServer" &&
                provider != "PostgreSQL")
            {
                throw new ArgumentException(
                    "Proveedor de base de datos no válido."
                );
            }

            lock (_lock)
            {
                _provider = provider;
            }
        }
    }
}
