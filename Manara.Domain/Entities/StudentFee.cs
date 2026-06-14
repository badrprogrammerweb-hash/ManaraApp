using Manara.Domain.Enums;

namespace Manara.Domain.Entities;

public class StudentFee : EntityBase
{
    public int StudentId { get; set; }
    public int FeeStructureId { get; set; }
    public int AcademicYearId { get; set; }
    public decimal TotalAmount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Unpaid;

    public Student Student { get; set; } = null!;
    public FeeStructure FeeStructure { get; set; } = null!;
    public AcademicYear AcademicYear { get; set; } = null!;
    public ICollection<Payment> Payments { get; set; } = [];

    public decimal AmountPaid => Payments.Sum(p => p.Amount);
    public decimal AmountRemaining => TotalAmount - AmountPaid;
}
