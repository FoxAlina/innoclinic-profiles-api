using InnoclinicProfiles.Domain.Common;

namespace InnoclinicProfiles.Domain.Entities;

public class Specialization : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public List<SpecializationDoctor> SpecializationDoctors { get; set; } = new();
}
