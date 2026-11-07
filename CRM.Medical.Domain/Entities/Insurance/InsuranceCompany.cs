namespace CRM.Medical.Domain.Entities.Insurance;

public sealed class InsuranceCompany : BaseEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
