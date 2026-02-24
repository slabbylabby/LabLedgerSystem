using System.ComponentModel.DataAnnotations;


namespace LabLedgerSystem.Domain.Entities;

public class Request
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public string? WellPosition { get; set; }
    public DateOnly DOJ { get; set; }
    public string? AuditText { get; set; }
    public string? AuditType { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public bool IsActive { get; set; }
}

