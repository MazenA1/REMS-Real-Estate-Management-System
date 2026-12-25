using Models;
using Models.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IUnitOwnershipRegistrationService
    {
        OperationResult<List<UnitOwnershipRegistrationResultItem>> Register(UnitOwnerRegistrationData data);
    }
}
