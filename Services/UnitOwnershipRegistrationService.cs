using Interfaces;
using Models;
using Models.Enum;
using Models.Persistence;
using Models.Storge;
using Models.Validation;
using Services.Validation;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class UnitOwnershipRegistrationService
        : IUnitOwnershipRegistrationService
    {
        private readonly IUnitOwnershipRegistrationValidator _validator;
        private readonly IFileStoradeServics _fileStorageService;
        private readonly IEncryptionService _encryptionService;
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IUnitOwnershipRegistrationRepository _repository;

        public UnitOwnershipRegistrationService(
            IUnitOwnershipRegistrationValidator validator,
            IFileStoradeServics fileStorageService,
            IEncryptionService encryptionService,
            IUnitOfWorkFactory unitOfWorkFactory,
            IUnitOwnershipRegistrationRepository repository
            )
        {
            _validator = validator;
            _fileStorageService = fileStorageService;
            _encryptionService = encryptionService;
            _unitOfWorkFactory = unitOfWorkFactory;
            _repository = repository;
        }

        private UnitOwnershipRecord BuildRecord(
        UnitOwnerRegistrationData data,
        List<(UnitOwnerRegistrationItem Owner, StagedFile File)> stagedOwners)
        {
            UnitOwnershipRecord record =
                new UnitOwnershipRecord
                {
                    UnitID = data.UnitID,
                    OwnershipStartDate = data.OwnershipStartDate,
                    CreatedByUserID = data.CreatedByUserID
                };

            foreach (var stagedOwner in stagedOwners)
            {
                UnitOwnerRegistrationItem owner =
                    stagedOwner.Owner;

                StagedFile stagedFile =
                    stagedOwner.File;

                byte[] encryptedDeedImagePath =
                    _encryptionService.Encrypt(
                        stagedFile.FinalRelativePath);

                UnitOwnerRecord ownerRecord =
                    new UnitOwnerRecord
                    {
                        ClientID = owner.ClientID,

                        OwnershipPercentage =
                            owner.OwnershipPercentage,

                        DeedNumber =
                            owner.DeedNumber,

                        DeedDate =
                            owner.DeedDate,

                        IsOwnershipRepresentative =
                            owner.IsOwnershipRepresentative,

                        EncryptedDeedImagePath =
                            encryptedDeedImagePath
                    };

                record.Owners.Add(ownerRecord);
            }

            return record;
        }

        public OperationResult<List<UnitOwnershipRegistrationResultItem>> Register(
        UnitOwnerRegistrationData data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            try
            {
                ValidationResult validationResult =
                    _validator.Validate(data);

                if (!validationResult.IsValid)
                {
                    return OperationResult<
                        List<UnitOwnershipRegistrationResultItem>>
                        .Fail(validationResult.Errors);
                }


                var fileErrors = new List<string>();

                foreach (UnitOwnerRegistrationItem owner in data.Owners)
                {
                    IReadOnlyList<string> ownerFileErrors =
                        _fileStorageService.ValidateSource(
                            owner.DeedImagePath,
                            StoredFileType.Image);

                    fileErrors.AddRange(ownerFileErrors);
                }

                if (fileErrors.Count > 0)
                {
                    return OperationResult<
                        List<UnitOwnershipRegistrationResultItem>>
                        .Fail(fileErrors);
                }


                using (IFileBatch files =
                    _fileStorageService.CreateBatch())
                {
                    var stagedOwners =
                        new List<(
                            UnitOwnerRegistrationItem Owner,
                            StagedFile File)>();

                    foreach (UnitOwnerRegistrationItem owner in data.Owners)
                    {
                        StagedFile stagedFile =
                            files.Stage(
                                owner.DeedImagePath,
                                StorageFolderType.Deed,
                                StoredFileType.Image);

                        stagedOwners.Add(
                            (owner, stagedFile));
                    }


                    UnitOwnershipRecord record =
                        BuildRecord(
                            data,
                            stagedOwners);


                    using (IUnitOfWork unitOfWork =
                        _unitOfWorkFactory.Begin())
                    {
                        List<UnitOwnershipRegistrationResultItem> registeredItems =
                            _repository.RegisterOwnership(
                                unitOfWork,
                                record); // record 

                        files.PromoteAll();

                        unitOfWork.Commit();

                        files.Complete();

                        return OperationResult<
                            List<UnitOwnershipRegistrationResultItem>>
                            .Ok(registeredItems);
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 50001)
            {
                return OperationResult<
                    List<UnitOwnershipRegistrationResultItem>>
                    .Fail(
                        new[]
                        {
                            "يوجد مالك واحد أو أكثر مسجلون بالفعل لهذه الوحدة."
                        });
            }
        }
    }
}
