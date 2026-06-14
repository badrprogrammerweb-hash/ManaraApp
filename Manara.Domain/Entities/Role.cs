namespace Manara.Domain.Entities;

public class Role : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = [];
}
