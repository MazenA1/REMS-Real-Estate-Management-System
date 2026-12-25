using Models;
using Models.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IFileStoradeServics
    {

        StoredFileResult SaveFile(string sourceFilePath, StorageFolderType folderType, StoredFileType fileType);

        bool DeleteFile(string relativePath);

        string GetFullPath(string relativePath);

        bool FileExists(string relativePath);

        /// <summary>
        /// Creates a new file batch used to manage multiple
        /// file operations as part of a single application operation.
        /// </summary>
        /// <returns>
        /// A new file batch instance.
        /// </returns>

        IFileBatch CreateBatch();

        IReadOnlyList<string> ValidateSource(
            string sourcePath, StoredFileType fileType);
    }
}
