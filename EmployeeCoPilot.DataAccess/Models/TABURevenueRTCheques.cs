using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    public class TABURevenueRTCheques : BaseEntity
    {
        public string BankName { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string ChequeNumber { get; set; }
        public decimal CollectedAmount { get; set; }

        public string RTOffice { get; set; }

        public string ProcedureNumber { get; set; }

        public string ProcedureType { get; set; }

        public string BeneName { get; set; }

        public string ReceiptNumber { get; set; }

        public string PaymentMethod { get; set; }

        public decimal ReceiptAmount { get; set; }

        public DateTime ReceiptDate { get; set; }

        public override int GetIdentity()
        {
            return 0;
        }
    }

    public class OfficeRevenueRTCheques : BaseEntity
    {
        public string BankName { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string ChequeNumber { get; set; }
        public decimal CollectedAmount { get; set; }

        public string RTOffice { get; set; }

        public override int GetIdentity()
        {
            return 0;
        }
    }

    public class ExcelSheetValidationResult 
    {
        public bool IsValid { get; set; }

        public string ValidationResultHTML {  get; set; }
    }

        public class TABURevenueRTChequesSummary : BaseEntity
    {
        public int TotalCount { get; set; }

        public decimal TotalAmount { get; set; }

        public int TotalProcedures { get; set; }

        public int TotalOffices { get; set; }

        public int TotalCheques { get; set; }

        public override int GetIdentity()
        {
            return 0;
        }
    }

    public struct PaymentMethods
    {
        public const string CHEQUE = "شيك";
    }

    public class ChequeReconciliationResult
    {
        public Dictionary<OfficeRevenueRTCheques, List<TABURevenueRTCheques>> CompletelyReconciled { get; set; } = new Dictionary<OfficeRevenueRTCheques, List<TABURevenueRTCheques>>();
        public Dictionary<OfficeRevenueRTCheques, List<TABURevenueRTCheques>> PartiallyReconciled { get; set; } = new Dictionary<OfficeRevenueRTCheques, List<TABURevenueRTCheques>>();
        public List<TABURevenueRTCheques> NotReconciledLegacy { get; set; } = new List<TABURevenueRTCheques>();
        public List<OfficeRevenueRTCheques> NotReconciledDeposited { get; set; } = new List<OfficeRevenueRTCheques>();
    }

    public class ReconciliationResultSummary :BaseEntity
    {
        public int TotalReconciledLegacy { get; set; }

        public int PartiallyReconciled { get; set; }

        public decimal ReconciledLegacyAmount { get; set; }

        public int TotalNotReconciledLegacy { get; set; }

        public int TotalNotReconciledOffice { get; set; }

        public decimal NotReconciledAmount { get; set; }

        public List<NotReconciledOffice> PartialReconciledOffices { get; set; }

        public List<TABURevenueRTCheques> NotReconciledLegacy { get; set; }

        public List<OfficeRevenueRTCheques> NotReconciledDeposited { get; set; }

        public override int GetIdentity()
        {
            return 0;
        }
    }

    public class NotReconciledOffice :BaseEntity
    {
        public string BankName { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string ChequeNumber { get; set; }
        public decimal CollectedAmount { get; set; }
        public string RTOffice { get; set; }

        public string Procedures { get; set; }
        public decimal DifferenceAmount { get; set; }

        public override int GetIdentity()
        {
            return 0;
        }
    }

    public class ReconciliationEngine
    {
        public ChequeReconciliationResult ReconcileCheques(
       List<TABURevenueRTCheques> legacyCheques,
       List<OfficeRevenueRTCheques> depositedCheques)
        {
            var result = new ChequeReconciliationResult();

            // Group legacy cheques by (ChequeNumber, BankName) and sum the CollectedAmount
            var legacyGrouped = legacyCheques
                .GroupBy(c => (c.ChequeNumber, c.BankName))
                .ToDictionary(
                    g => g.Key,
                    g => new
                    {
                        Cheques = g.ToList(),
                        TotalCollectedAmount = g.Sum(x => x.CollectedAmount),
                        ChequeDate = g.First().ChequeDate // Assume first record's date
                    });

            // Convert deposited cheques into a dictionary for fast lookup
            var depositedDict = depositedCheques.ToDictionary(
                c => (c.ChequeNumber, c.BankName),
                c => c);

            // Process legacy records
            foreach (var legacyEntry in legacyGrouped)
            {
                var (chequeNumber, bankName) = legacyEntry.Key;
                var legacyRecords = legacyEntry.Value.Cheques;
                var totalLegacyAmount = legacyEntry.Value.TotalCollectedAmount;
                var legacyChequeDate = legacyEntry.Value.ChequeDate;

                if (depositedDict.TryGetValue((chequeNumber, bankName), out var deposited))
                {
                    // Check the four matching criteria
                    bool dateMatch = legacyChequeDate?.Date == deposited.ChequeDate?.Date;
                    bool amountMatch = totalLegacyAmount == deposited.CollectedAmount;
                    bool bankMatch = bankName == deposited.BankName;
                    bool numberMatch = chequeNumber == deposited.ChequeNumber;
                    decimal amountDiff = totalLegacyAmount - deposited.CollectedAmount;

                    int matchCount = new[] { dateMatch, amountMatch, bankMatch, numberMatch }.Count(m => m);

                    if (matchCount == 4)
                    {
                        // Completely Reconciled
                        result.CompletelyReconciled.Add(deposited, legacyRecords);
                    }
                    else if (matchCount == 3)
                    {
                        // Partially Reconciled
                        result.PartiallyReconciled.Add(deposited, legacyRecords);
                    }
                    else
                    {
                        // Not reconciled
                        result.NotReconciledLegacy.AddRange(legacyRecords);
                        result.NotReconciledDeposited.Add(deposited);
                    }

                    // Remove matched items to track unmatched deposited records later
                    depositedDict.Remove((chequeNumber, bankName));
                }
                else
                {
                    // No match found in deposited records
                    result.NotReconciledLegacy.AddRange(legacyRecords);
                }
            }

            // Remaining deposited cheques are not reconciled
            result.NotReconciledDeposited.AddRange(depositedDict.Values);

            return result;
        }

    }

}

