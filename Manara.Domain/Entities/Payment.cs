namespace Manara.Domain.Entities;

public class Payment : EntityBase
{
    public int StudentFeeId { get; set; }
    public decimal Amount { get; set; }
    public DateOnly PaymentDate { get; set; }
    public string? ReceiptNumber { get; set; }
    public int? ReceivedByUserId { get; set; }
    public string? Notes { get; set; }

    public StudentFee StudentFee { get; set; } = null!;
    public User? ReceivedBy { get; set; }
}
