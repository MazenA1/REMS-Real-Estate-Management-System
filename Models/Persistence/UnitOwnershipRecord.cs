using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Persistence
{
    public class UnitOwnershipRecord
    {
        public int UnitID { get; set; }

        public DateTime OwnershipStartDate { get; set; }

        public int CreatedByUserID { get; set; }

        public Guid OperationToken { get; set; }
            = Guid.NewGuid();

        public List<UnitOwnerRecord> Owners { get; set; }
            = new List<UnitOwnerRecord>();
    }
}
