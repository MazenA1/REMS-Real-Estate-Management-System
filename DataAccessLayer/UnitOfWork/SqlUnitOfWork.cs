using Interfaces;
using System;
using System.Data.SqlClient;

namespace DataAccessLayer.UnitOfWork
{
    /// <summary>
    /// Represents a SQL Server unit of work that owns
    /// a single database connection and transaction.
    /// </summary>
    internal sealed class SqlUnitOfWork : IUnitOfWork
    {
        private readonly SqlConnection _connection;
        private readonly SqlTransaction _transaction;
        private IAppLogger _logger;
        private bool _completed;
        private bool _disposed;

        /// <summary>
        /// Gets the SQL connection used by this unit of work.
        /// Intended for repository implementations inside
        /// the DataAccessLayer.
        /// </summary>
        internal SqlConnection Connection => _connection;

        /// <summary>
        /// Gets the SQL transaction used by this unit of work.
        /// Intended for repository implementations inside
        /// the DataAccessLayer.
        /// </summary>
        internal SqlTransaction Transaction => _transaction;

        /// <summary>
        /// Creates a new SQL unit of work,
        /// opens a database connection,
        /// and immediately begins a transaction.
        /// </summary>
        /// <param name="connectionString">
        /// The SQL Server connection string.
        /// </param>
        public SqlUnitOfWork(string connectionString, IAppLogger logger)
        {
            this._logger = logger;

            _connection =
                new SqlConnection(connectionString);

            try
            {
                _connection.Open();

                _transaction =
                    _connection.BeginTransaction("UnitOwnershipRegistration");
                

            }
            catch
            {
                _connection.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Commits the current database transaction.
        /// </summary>
        public void Commit()
        {
            if (_completed)
                return;

            try
            {
                _transaction.Commit();
            }
            catch
            {
                throw;
            }


            _completed = true;
        }

        /// <summary>
        /// Rolls back the current database transaction
        /// if it has not already been completed.
        /// </summary>
        public void Rollback()
        {
            if (_completed)
                return;

            try
            {
                _transaction.Rollback();
            }
            catch
            {
                throw;
            }

            _completed = true;
        }

        /// <summary>
        /// Releases the transaction and connection.
        ///
        /// If Commit() or Rollback() was not explicitly called,
        /// the transaction is rolled back automatically.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
                return;

            try
            {
                if (!_completed)
                {
                    try
                    {
                        _transaction.Rollback();
                    }
                    catch (Exception ex) 
                    {
                        _logger.LogError("Failed to roll back SQL transaction during disposal.", ex);
                    }
                }
            }
            finally
            {
                _transaction.Dispose();
                _connection.Dispose();

                _disposed = true;
            }
        }
    }
}