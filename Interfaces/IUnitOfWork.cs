using System;

namespace Interfaces
{
    /// <summary>
    /// Represents a database unit of work that manages
    /// a single database transaction.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Commits all database changes made within
        /// the current transaction.
        /// </summary>
        void Commit();

        /// <summary>
        /// Rolls back all database changes made within
        /// the current transaction.
        /// </summary>
        void Rollback();
    }
}