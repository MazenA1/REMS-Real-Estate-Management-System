using Models;
using Models.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    /// <summary>
    /// Defines the validation contract for unit ownership
    /// registration operations.
    /// </summary>
    public interface IUnitOwnershipRegistrationValidator
    {

        /// <summary>
        /// Validates the supplied unit ownership registration data
        /// against the application's business rules.
        /// </summary>
        /// <param name="data">
        /// The unit ownership registration data to validate.
        /// </param>
        /// <returns>
        /// A validation result containing any business rule violations.
        /// </returns>
        ValidationResult Validate(
            UnitOwnerRegistrationData data);
    }
}
