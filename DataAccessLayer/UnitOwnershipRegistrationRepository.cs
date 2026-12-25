using DataAccessLayer.UnitOfWork;
using Helpers;
using Interfaces;
using Models;
using Models.Persistence;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace DataAccessLayer.Repositories
{
    public class UnitOwnershipRegistrationRepository
        : IUnitOwnershipRegistrationRepository
    {
        private DataTable _CreateOwnersDataTable(IEnumerable<UnitOwnerRecord> owners) 
        {

            if (owners == null)
            {
                throw new ArgumentNullException(nameof(owners));
            }

            DataTable tblOwners = new DataTable(); 
            
            tblOwners.Columns.Add(
                "ClientID",
                typeof(int));

            tblOwners.Columns.Add(
                "OwnershipPercentage",
                typeof(decimal));

            tblOwners.Columns.Add(
                "DeedNumber",
                typeof(string));

            tblOwners.Columns.Add(
                "DeedDate",
                typeof(DateTime));

            tblOwners.Columns.Add(
                "EncryptedDeedImagePath",
                typeof(byte[]));

            tblOwners.Columns.Add(
                "IsOwnershipRepresentative",
                typeof(bool));

            foreach (UnitOwnerRecord owner in owners)
            {

                if (owner == null)
                {
                    throw new InvalidOperationException("The owner collection contains a null item.");
                }

                tblOwners.Rows.Add(
                    owner.ClientID,
                    owner.OwnershipPercentage,
                    owner.DeedNumber,
                    owner.DeedDate,
                    owner.EncryptedDeedImagePath,
                    owner.IsOwnershipRepresentative);
            }

            return tblOwners;
        }
        private List<UnitOwnershipRegistrationResultItem> _MapRegistrationResult(DataTable table)
        {
            if (table == null)
            {
                throw new ArgumentNullException(nameof(table));
            }

            if (!table.Columns.Contains("ClientID") ||
                !table.Columns.Contains("UnitOwnerID") ||
                !table.Columns.Contains("UnitOwnershipID"))
            {
                throw new InvalidOperationException(
                    "The registration result does not contain the expected columns.");
            }

            var results =
                new List<UnitOwnershipRegistrationResultItem>();

            foreach (DataRow row in table.Rows)
            {
                if (row.IsNull("ClientID") ||
                    row.IsNull("UnitOwnerID") ||
                    row.IsNull("UnitOwnershipID"))
                {
                    throw new InvalidOperationException(
                        "The registration result contains null identifier values.");
                }

                UnitOwnershipRegistrationResultItem item =
                    new UnitOwnershipRegistrationResultItem
                    {
                        ClientID =
                            Convert.ToInt32(row["ClientID"]),

                        UnitOwnerID =
                            Convert.ToInt32(row["UnitOwnerID"]),

                        UnitOwnershipID =
                            Convert.ToInt32(row["UnitOwnershipID"])
                    };

                results.Add(item);
            }

            return results;
        }
        public List<UnitOwnershipRegistrationResultItem> RegisterOwnership(
            IUnitOfWork unitOfWork,
            UnitOwnershipRecord record)
        {
            
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            if (record == null)
            {
                throw new ArgumentNullException(nameof(record));
            }

            SqlUnitOfWork sqlUnitOfWork =
                unitOfWork as SqlUnitOfWork;


            if (sqlUnitOfWork == null)
            {
                throw new InvalidOperationException(
                    "The provided unit of work must be a SqlUnitOfWork.");
            }

            SqlConnection connection =
                sqlUnitOfWork.Connection;

            SqlTransaction transaction =
                sqlUnitOfWork.Transaction;

            DataTable ownersTable = _CreateOwnersDataTable(record.Owners);

            SqlParameter[] parameters =
            {
                new SqlParameter(
                    "@UnitID",
                    SqlDbType.Int)
                {
                    Value = record.UnitID
                },

                new SqlParameter(
                    "@OwnershipStartDate",
                    SqlDbType.Date)
                {
                    Value = record.OwnershipStartDate.Date
                },

                new SqlParameter(
                    "@CreatedByUserID",
                    SqlDbType.Int)
                {
                    Value = record.CreatedByUserID
                },

                new SqlParameter(
                    "@Owners",
                    SqlDbType.Structured)
                {
                    TypeName =
                        "dbo.UnitOwnershipRegistrationTableType",

                    Value = ownersTable
                }
            };

            DataTable result =
                SqlHelper.ExecuteDataTable(
                    connection,
                    transaction,
                    "SP_RegisterUnitOwnership",
                    parameters);


            if (result == null)
            {
                throw new InvalidOperationException(
                    "The registration stored procedure returned no result table.");
            }

            if (result.Rows.Count == 0)
            {
                throw new InvalidOperationException(
                    "The registration stored procedure completed without returning any registration results.");
            }


             return _MapRegistrationResult(result);

        }
    }
}