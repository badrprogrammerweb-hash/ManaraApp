namespace Manara.Domain.Entities;

public class Guardian : EntityBase
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Relation { get; set; } = string.Empty;

    public ICollection<Student> Students { get; set; } = [];
}
