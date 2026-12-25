using Interfaces;

namespace DataAccessLayer.UnitOfWork
{
    /// <summary>
    /// Creates new SQL Server unit-of-work instances.
    /// Each created unit of work owns its own database
    /// connection and transaction.
    /// </summary>
    public sealed class SqlUnitOfWorkFactory
        : IUnitOfWorkFactory
    {
        private readonly string _connectionString;

        private IAppLogger _logger;

        /// <summary>
        /// Creates a new unit-of-work factory using
        /// the specified database connection string.
        /// </summary>
        /// <param name="connectionString">
        /// The SQL Server connection string used when
        /// creating database transactions.
        /// </param>
        public SqlUnitOfWorkFactory(
            string connectionString, IAppLogger logger)
        {
            _connectionString = connectionString;
            _logger = logger;
        }

        /// <summary>
        /// Creates a new unit of work and starts
        /// a new database transaction.
        /// </summary>
        public IUnitOfWork Begin()
        {
            return new SqlUnitOfWork(
                _connectionString, _logger);
        }
    }
}