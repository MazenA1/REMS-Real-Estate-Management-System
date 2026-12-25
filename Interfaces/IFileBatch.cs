using Models.Enum;
using Models.Storge;
using System;

namespace Interfaces
{
    /// <summary>
    /// Represents a group of file operations that belong
    /// to the same application transaction.
    /// </summary>
    public interface IFileBatch : IDisposable
    {
        /// <summary>
        /// Copies a source file into the staging directory
        /// and prepares its final relative path.
        /// </summary>
        /// <param name="sourcePath">
        /// The original source path selected by the user.
        /// </param>
        /// <param name="folderType">
        /// The destination storage folder.
        /// </param>
        /// <param name="fileType">
        /// The type of file being staged.
        /// </param>
        /// <returns>
        /// Information about the staged file.
        /// </returns>
        StagedFile Stage(
            string sourcePath,
            StorageFolderType folderType,
            StoredFileType fileType);

        /// <summary>
        /// Moves all staged files to their final storage locations.
        /// </summary>
        void PromoteAll();

        /// <summary>
        /// Marks the batch as successfully completed.
        /// After completion, disposing the batch will not roll back the files.
        /// </summary>
        void Complete();

        /// <summary>
        /// Rolls back all file operations performed by this batch.
        /// </summary>
        void Rollback();
    }
}