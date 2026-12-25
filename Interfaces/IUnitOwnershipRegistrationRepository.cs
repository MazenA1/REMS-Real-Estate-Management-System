using Models.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IUnitOwnershipRegistrationRepository
    {
        List<UnitOwnershipRegistrationResultItem> RegisterOwnership(
            IUnitOfWork unitOfWork,
            UnitOwnershipRecord record);
    }
}
