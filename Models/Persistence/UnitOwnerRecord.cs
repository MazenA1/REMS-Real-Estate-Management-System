using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Persistence
{
    public class UnitOwnerRecord
    {
        public int ClientID { get; set; }

        public decimal OwnershipPercentage { get; set; }

        public string DeedNumber { get; set; }

        public DateTime? DeedDate { get; set; }

        public byte[] EncryptedDeedImagePath { get; set; }

        public bool IsOwnershipRepresentative { get; set; }
    }
}