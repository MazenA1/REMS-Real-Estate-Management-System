using System.Collections.Generic;

namespace Models.Validation
{
    /// <summary>
    /// Represents the result of a validation operation
    /// and contains any validation errors that were found.
    /// </summary>
    public class ValidationResult
    {
        /// <summary>
        /// Gets the collection of validation errors.
        /// </summary>
        public List<string> Errors { get; }
            = new List<string>();

        /// <summary>
        /// Indicates whether the validation completed successfully
        /// without any errors.
        /// </summary>
        public bool IsValid =>
            Errors.Count == 0;

        /// <summary>
        /// Adds a validation error to the result.
        /// </summary>
        /// <param name="error">
        /// The validation error message to add.
        /// </param>
        public void AddError(string error)
        {
            Errors.Add(error);
        }
    }
}