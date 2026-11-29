namespace AmtSystem.Core.Models;

public class TransactionRecord
{
    // item
    public int TransactionId { get; set; }
    public string Tag { get; set; } = "";
    public string SerialNumber { get; set; } = "";
    public string Category_String { get; set; } = "";
    public string Model { get; set; } = "";
    public string ConditionOut { get; set; } = "";
    public string ConditionIn { get; set; } = "";
    public DateTime? ReturnedAt { get; set; }
    public string Remarks { get; set; } = "";

    // batch
    public int BatchId { get; set; }
    public DateTime BatchDate { get; set; }
    public string PersonnelName { get; set; } = "";
    public string EmployeeNo { get; set; } = "";
    public string TransactionType { get; set; } = "";
    public string IssuedBy { get; set; } = "";

    // derived in code-behind after loading
    public int BatchItemCount { get; set; }
    public int BatchReturnedCount { get; set; }
    public string BatchStatus { get; set; } = "";
}