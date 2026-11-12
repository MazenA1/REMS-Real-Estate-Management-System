using Interfaces;
using Models;
using Models.Validation;
using System.Collections.Generic;
using System.Linq;

namespace Services.Validation
{
    /// <summary>
    /// Validates unit ownership registration data
    /// against the application's business rules.
    /// </summary>
    public class UnitOwnershipRegistrationValidator
        : IUnitOwnershipRegistrationValidator
    {
        /// <summary>
        /// Validates the supplied unit ownership registration data.
        /// </summary>
        /// <param name="data">
        /// The registration data to validate.
        /// </param>
        /// <returns>
        /// A validation result containing any detected validation errors.
        /// </returns>
        public ValidationResult Validate(
            UnitOwnerRegistrationData data)
        {
            ValidationResult result =
                new ValidationResult();

            if (data == null)
            {
                result.AddError(
                    "Registration data is required.");

                return result;
            }

            _ValidateUnit(data, result);

            _ValidateOwners(data, result);

            return result;
        }

        /// <summary>
        /// Validates the selected unit information.
        /// </summary>
        private void _ValidateUnit(
            UnitOwnerRegistrationData data,
            ValidationResult result)
        {
            if (data.UnitID <= 0)
            {
                result.AddError(
                    "يجب اختيار وحدة صالحة."); 
            }
        }

        /// <summary>
        /// Validates the selected owners information.
        /// </summary>
        private void _ValidateOwners(
            UnitOwnerRegistrationData data,
            ValidationResult result)
        {
            if (data.Owners == null ||
                data.Owners.Count == 0)
            {
                result.AddError(
                    "يجب إضافة مالك واحد على الأقل."); 

                return;
            }

            _ValidateOwnerIdentifiers(
                data.Owners,
                result);

            _ValidateOwnershipPercentages(
                data.Owners,
                result);

            _ValidateDuplicateOwners(
                data.Owners,
                result);

            _ValidateOwnersDeedInformation(
                data.Owners, 
                result);

        }

        private void _ValidateOwnerIdentifiers(
        IEnumerable<UnitOwnerRegistrationItem> owners,
        ValidationResult result)
        {
            foreach (UnitOwnerRegistrationItem owner in owners)
            {
                if (owner == null)
                {
                    result.AddError(
                        "لا يمكن أن تكون بيانات المالك فارغة.");

                    continue;
                }

                if (owner.ClientID <= 0)
                {
                    result.AddError(
                        "يجب أن يكون كل مالك مرتبطًا بعميل صالح."); 
                }
            }
        }

        private void _ValidateOwnershipPercentages(
        IEnumerable<UnitOwnerRegistrationItem> owners,
        ValidationResult result)
        {
            foreach (UnitOwnerRegistrationItem owner in owners)
            {
                if (owner == null)
                    continue;

                if (owner.OwnershipPercentage < 0 ||
                    owner.OwnershipPercentage > 100)
                {
                    result.AddError(
                        $"يجب أن تكون نسبة ملكية العميل رقم {owner.ClientID} " +
                        "أكبر من 0 وألا تتجاوز 100.");
                }
            }

            decimal totalPercentage =
                owners
                    .Where(owner => owner != null)
                    .Sum(owner => owner.OwnershipPercentage);

            if (totalPercentage != 100m)
            {
                result.AddError(
                    "يجب أن يساوي مجموع نسب الملكية 100%. " +
                    $"المجموع الحالي هو {totalPercentage}%.");
            }
        }

        private void _ValidateDuplicateOwners(
        IEnumerable<UnitOwnerRegistrationItem> owners,
        ValidationResult result)
        {
            var duplicateClientIDs =
                owners
                    .Where(owner => owner != null && owner.ClientID > 0)
                    .GroupBy(owner => owner.ClientID)
                    .Where(group => group.Count() > 1)
                    .Select(group => group.Key);

            foreach (int clientID in duplicateClientIDs)
            {
                result.AddError(
                    $"لا يمكن تسجيل العميل رقم {clientID} أكثر من مرة.");
            }
        }

        private void _ValidateOwnersDeedInformation(
            IEnumerable<UnitOwnerRegistrationItem> owners,
            ValidationResult result)
        {
            foreach (var owner in owners)
            {
                if (owner == null || owner.ClientID <= 0)
                    continue;

                if (string.IsNullOrWhiteSpace(owner.DeedNumber))
                {
                    result.AddError(
                        $"يجب إدخال رقم سند الملكية للمالك '{owner.ClientID}'.");
                }

                if (!owner.DeedDate.HasValue)
                {
                    result.AddError(
                        $"يجب إدخال تاريخ سند الملكية للمالك '{owner.ClientID}'.");
                }

                if (string.IsNullOrWhiteSpace(owner.DeedImagePath))
                {
                    result.AddError(
                        $"يجب إرفاق صورة سند الملكية للمالك '{owner.ClientID}'."); 
                }
            }
        }
    }   
}