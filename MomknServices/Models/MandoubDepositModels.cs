using System;
using System.Collections.Generic;

namespace MomknServices.Models.MandoubDepositModels
{
    // Values of MandoubDepositStatus
    public enum MandoubDepositStatus
    {
        Submitted = 1,
        Pending = 2,
        Rejected = 3,
        Approved = 4
    }

    // Codes returned by MandoubDeposit_Validate / MandoubDeposit_Add
    public static class MandoubDepositResult
    {
        public const int Ok = 0;
        public const int NotMandoub = -1;
        public const int InvalidType = -2;
        public const int DuplicateReceipt = -3;
        public const int NotActive = -4;
    }

    // Row of MandoubDeposit_GetTypes
    public class MandoubDepositType
    {
        public int Id { get; set; }
        public string ArName { get; set; }
        public string EnName { get; set; }
    }

    // Form fields of POST api/mandoubdeposits after validation
    public class MandoubDepositRequest
    {
        public int DepositTypeId { get; set; }
        public decimal Amount { get; set; }
        public string ReceiptNo { get; set; }
        public DateTime ReceiptDate { get; set; }
        public string Notes { get; set; }
    }

    public class MandoubDepositCreated
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public MandoubDepositStatus StatusId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // Row of MandoubDeposit_GetByCenter
    public class MandoubDepositItem
    {
        public int Id { get; set; }
        public int DepositTypeId { get; set; }
        public string DepositTypeName { get; set; }
        public decimal Amount { get; set; }
        public string ReceiptNo { get; set; }
        public DateTime ReceiptDate { get; set; }
        public string Notes { get; set; }
        public MandoubDepositStatus StatusId { get; set; }
        public string StatusName { get; set; }
        public string RejectReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
    }

    public class MandoubDepositStatusTotal
    {
        public MandoubDepositStatus StatusId { get; set; }
        public string StatusName { get; set; }
        public int Count { get; set; }
        public decimal Amount { get; set; }
    }

    public class MandoubDepositsList
    {
        public List<MandoubDepositStatusTotal> Totals { get; set; } = new List<MandoubDepositStatusTotal>();
        public List<MandoubDepositItem> Items { get; set; } = new List<MandoubDepositItem>();
    }

    // Response of the iDrive upload service
    public class IDriveUploadResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string FileUrl { get; set; }
        public string Key { get; set; }
    }
}
