namespace Manara.Domain.Entities;

public class GradeLevel : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
    public int LevelOrder { get; set; }

    public ICollection<Class> Classes { get; set; } = [];
    public ICollection<Subject> Subjects { get; set; } = [];
    public ICollection<FeeStructure> FeeStructures { get; set; } = [];
}
