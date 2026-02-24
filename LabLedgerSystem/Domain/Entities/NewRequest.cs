namespace LabLedgerSystem.Domain.Entities;

public class NewRequest
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public string? Status { get; set; }
    public string? Priority { get; set; }
    public string? Category { get; set; } 

}

    