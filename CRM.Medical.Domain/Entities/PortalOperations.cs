namespace CRM.Medical.Domain.Entities;

public sealed class SpecialAccountTransaction : BaseEntity
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public decimal Amount { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? Note { get; set; }
}

public sealed class SpecialAccountTask : BaseEntity
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly DueDate { get; set; }
    public TimeOnly? DueTime { get; set; }
    public bool ReminderEnabled { get; set; }
    public bool ReminderSent { get; set; }
    public bool Completed { get; set; }
}

public sealed class UserAddress : BaseEntity
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public bool IsDefault { get; set; }
}

public sealed class UserSubscription : BaseEntity
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int SubscriptionPackageId { get; set; }
    public SubscriptionPackage SubscriptionPackage { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalTests { get; set; }
    public int RemainingTests { get; set; }
    public DateTime? LastProcedureDate { get; set; }
    public DateTime? NextProcedureDate { get; set; }
    public DateOnly? LastReminderDate { get; set; }
    public bool IsActive { get; set; }
}

public sealed class ContactSetting : BaseEntity
{
    public int Id { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? Whatsapp { get; set; }
    public string? Facebook { get; set; }
    public string? Instagram { get; set; }
    public string? Twitter { get; set; }
}

public sealed class ContactMessage : BaseEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
}
