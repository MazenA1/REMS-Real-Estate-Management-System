using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Storge
{
    /// <summary>
    /// Represents a file that is temporarily staged
    /// during a file storage operation.
    /// </summary>
    public class StagedFile
    {
        /// <summary>
        /// Gets the full temporary path of the file
        /// inside the staging directory.
        /// </summary>
        public string StagedFullPath { get; } 

        /// <summary>
        /// Gets the relative path where the file
        /// will be stored permanently.
        /// </summary>
        public string FinalRelativePath { get; } 

        /// <summary>
        /// Indicates whether the file has been moved
        /// from the staging directory to its final location.
        /// </summary>
        public bool IsPromoted { get; set; }

        public StagedFile(
            string stagedFullPath,
            string finalRelativePath)
        {
            StagedFullPath = stagedFullPath;
            FinalRelativePath = finalRelativePath;
        }
    }
}
