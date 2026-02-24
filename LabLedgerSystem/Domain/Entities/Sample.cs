using LabLedgerSystem.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

namespace LabLedgerSystem.Domain.Entities;

public class Sample
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    [Required]
    [MaxLength(200)]
    public string Name { get; private set; } = string.Empty;

    [MaxLength(100)]
    public string ChemicalFormula { get; private set; } = string.Empty;

    public decimal QuantityAvailable { get; private set; }

    [MaxLength(20)]
    public string Unit { get; private set; } = "mL";

    public DateTime ExpirationDate { get; private set; }

    public bool IsActive { get; private set; } = true;

    // Concurrency token
    [Timestamp]
    public byte[] RowVersion { get; private set; } = default!;

    // Foreign Keys (we'll wire later)
    public Guid StorageLocationId { get; private set; }

    // Navigation property
    public StorageLocation? StorageLocation { get; private set; }

    private Sample() { } // Required for EF

    public Sample(
        string name,
        string chemicalFormula,
        decimal quantityAvailable,
        string unit,
        DateTime expirationDate,
        Guid storageLocationId)
    {
        Name = name;
        ChemicalFormula = chemicalFormula;
        QuantityAvailable = quantityAvailable;
        Unit = unit;
        ExpirationDate = expirationDate;
        StorageLocationId = storageLocationId;
    }

    public void DeductQuantity(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        if (ExpirationDate < DateTime.UtcNow)
            throw new InvalidOperationException("Cannot deduct from expired sample.");

        if (QuantityAvailable < amount)
            throw new InvalidOperationException("Insufficient quantity available.");

        QuantityAvailable -= amount;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}