using Interfaces;
using Models.Enum;
using Models.Storge;
using System;
using System.Collections.Generic;
using System.IO;

/// <summary>
/// Manages a group of files that belong to the same application operation.
///
/// Files are first copied to a temporary staging directory.
/// They can later be promoted to their final storage locations.
///
/// If the operation fails before completion, the batch can roll back
/// and remove both staged and promoted files.
/// </summary>
internal sealed class FileBatch : IFileBatch
{
    private readonly IAppLogger _logger;

    // Root directory used by the application's file storage.
    // Example:
    // F:\Files
    private readonly string _rootPath;

    // Temporary directory created specifically for this batch.
    // Every FileBatch gets its own unique staging directory.
    //
    // Example:
    // F:\Files\staging\7a8f...
    private readonly string _stagingDirectory;

    // Indicates whether the complete operation finished successfully.
    //
    // false:
    // The batch has not been completed yet and should be rolled back
    // when Dispose() is called.
    //
    // true:
    // The operation succeeded and the final files must be preserved.
    private bool _completed;

    // Keeps track of every file staged during this batch.
    //
    // This list allows the batch to know:
    // - which files belong to the current operation,
    // - which files were already promoted,
    // - which files must be deleted if rollback is required.
    private readonly List<StagedFile> _files = new List<StagedFile>();

    /// <summary>
    /// Creates a new file batch and a unique staging directory
    /// for the current operation.
    /// </summary>
    /// <param name="rootPath">
    /// The application's root file-storage directory.
    /// Example: F:\Files
    /// </param>
    public FileBatch(string rootPath, IAppLogger logger)
    {
        _logger = logger;
        _rootPath = rootPath;

        // Create a unique staging directory for this specific batch.
        //
        // Example:
        // D:\Files\staging\0f14c74d...
        //
        // Using a unique GUID prevents different registration operations
        // from sharing or interfering with the same temporary directory.

        try
        {
            _stagingDirectory =
                Path.Combine(
                    _rootPath,
                    "_staging",
                    Guid.NewGuid().ToString("N"));
        }
        catch
        {
            throw;
        }

        // Creates the staging directory if it does not already exist.
        Directory.CreateDirectory(_stagingDirectory);
    }

    /// <summary>
    /// Copies a source file into the temporary staging directory
    /// and prepares the relative path that will be used when the file
    /// is later moved to its final storage location.
    /// </summary>
    /// <param name="sourcePath">
    /// The original path of the file selected by the user.
    /// </param>
    /// <param name="folderType">
    /// The final storage folder category.
    /// Example: Deed, People, Properties.
    /// </param>
    /// <param name="fileType">
    /// The logical type of the stored file.
    /// Example: Image, Pdf, Document.
    /// Currently reserved for file-type-specific handling or validation.
    /// </param>
    /// <returns>
    /// A StagedFile containing the temporary physical path
    /// and the final relative storage path.
    /// </returns>
    public StagedFile Stage(
        string sourcePath,
        StorageFolderType folderType,
        StoredFileType fileType)
    {

        if (sourcePath == null)
        {
            throw new ArgumentNullException(nameof(sourcePath));
        }

        if (string.IsNullOrWhiteSpace(sourcePath))
        {
            throw new ArgumentException("Source path cannot be empty");
        }

        // Preserve the original file extension.
        //
        // Example:
        // C:\Desktop\deed.JPG
        // becomes:
        // .jpg
        string extension =
            Path.GetExtension(sourcePath).ToLowerInvariant();


        // Generate a unique stored file name so that files
        // with identical original names do not conflict.
        //
        // Example:
        // deed.jpg
        // becomes:
        // f502ab69....jpg
        string storedFileName =
            Guid.NewGuid().ToString("N") + extension;


        // Build the full temporary path inside the staging directory.
        //
        // Example:
        // F:\Files\staging\BatchGuid\FileGuid.jpg
        string stagedFullPath =
            Path.Combine(
                _stagingDirectory,
                storedFileName);


        // Prepare the final relative path.
        //
        // Example:
        // Deed\FileGuid.jpg
        //
        // We keep this path relative so that the database does not depend
        // on the physical root path of the current machine.
        string finalRelativePath =
            Path.Combine(
                folderType.ToString(),
                storedFileName);


        // Copy the original source file into staging.
        //
        // The file is NOT considered permanently stored yet.
        File.Copy(
            sourcePath,
            stagedFullPath,
            overwrite: false);


        // Create an object that tracks the current temporary location
        // and the future final relative location of this file.
        StagedFile stagedFile =
            new StagedFile(
                stagedFullPath,
                finalRelativePath);


        // This file as part of the current batch.
        //
        // This is required later by PromoteAll() and Rollback().
        _files.Add(stagedFile);

        return stagedFile;
    }

    /// <summary>
    /// Moves all files in the batch from the staging directory
    /// to their final storage locations.
    /// </summary>
    /// <remarks>
    /// This operation should be executed immediately before
    /// committing the related database transaction.
    /// </remarks>
    public void PromoteAll()
    {
        foreach (StagedFile file in _files)
        {

            // Convert the final relative path into a full physical path.
            //
            // Example:
            //
            // Root:
            // F:\Files
            //
            // Relative:
            // Deed\FileGuid.jpg
            //
            // Result:
            // F:\Files\Deed\FileGuid.jpg
            string finalFullPath =
                Path.Combine(
                    _rootPath,
                    file.FinalRelativePath);


            // Get the final directory.
            //
            // Example:
            // F:\Files\Deed
            string finalDirectory =
                Path.GetDirectoryName(finalFullPath);

            // Ensure that the destination directory exists.
            Directory.CreateDirectory(finalDirectory);


            // Move the file from staging to its final location.
            //
            // The staging directory and final directory should preferably
            // exist on the same volume so this operation stays fast.
            File.Move(
                file.StagedFullPath,
                finalFullPath);


            // IMPORTANT:
            // Mark the file as promoted only AFTER File.Move succeeds.
            //
            // Rollback() uses this value to determine whether the file
            // must be deleted from staging or from the final directory.

            file.IsPromoted = true;
        }
    }

    /// <summary>
    /// Rolls back all file operations performed by this batch.
    ///
    /// Files that were already promoted are deleted from their
    /// final locations, while files still in staging are deleted
    /// from the staging directory.
    /// </summary>
    public void Rollback()
    {
        foreach (StagedFile file in _files)
        {
            try
            {
                // Determine the file's current physical location.
                //
                // Promoted:
                // Delete it from the final storage directory.
                //
                // Not promoted:
                // Delete it from the staging directory.
                string pathToDelete =
                    file.IsPromoted
                        ? Path.Combine(
                            _rootPath,
                            file.FinalRelativePath)
                        : file.StagedFullPath;

                TryDeleteFile(pathToDelete);
            }
            catch(Exception ex)
            {
                _logger.LogError(
                    "Failed to clean up a file during file batch rollback.",
                    ex);
            }

        }

        // After cleaning the files, remove the temporary directory
        // created for this batch.
        TryDeleteDirectory(_stagingDirectory);
    }

    /// <summary>
    /// Attempts to delete a file without allowing a cleanup failure
    /// to throw another exception.
    /// </summary>
    /// <param name="path">
    /// Full physical path of the file to delete.
    /// </param>
    private void TryDeleteFile(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                $"Failed to delete file during file batch rollback. Path: {path}",
                ex);
        }
    }

    /// <summary>
    /// Attempts to delete a directory and all of its remaining contents
    /// without allowing cleanup errors to throw another exception.
    /// </summary>
    /// <param name="directory">
    /// Full physical path of the directory to delete.
    /// </param>
    private void TryDeleteDirectory(string directory)
    {
        try
        {
            if (Directory.Exists(directory))
            {
                // recursive:true removes any remaining files
                // or subdirectories inside the staging directory.
                Directory.Delete(
                    directory,
                    recursive: true);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                $"Failed to delete staging directory during file batch rollback. Directory: {directory}",
                ex);
        }
    }

    /// <summary>
    /// Marks the batch as successfully completed.
    ///
    /// After this method is called, Dispose() will no longer
    /// perform a rollback.
    /// </summary>
    public void Complete()
    {
        // Mark the operation as successfully completed.
        _completed = true;

        // At this point all staged files should already have been
        // promoted, so the staging directory should be empty.
        // Remove it as final cleanup.
        TryDeleteDirectory(_stagingDirectory);
    }

    /// <summary>
    /// Releases the batch.
    ///
    /// If Complete() was not called, the operation is treated as
    /// unsuccessful and all file changes are rolled back automatically.
    /// </summary>
    public void Dispose()
    {
        if (!_completed)
        {
            Rollback();
        }
    }

}