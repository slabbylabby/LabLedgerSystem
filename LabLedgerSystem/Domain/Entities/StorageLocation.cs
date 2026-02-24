using LabLedgerSystem.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace LabLedgerSystem.Domain.Entities;

public class StorageLocation
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    [Required]
    [MaxLength(100)]
    public string Building { get; private set; } = string.Empty;

    [MaxLength(100)]
    public string Room { get; private set; } = string.Empty;

    [MaxLength(100)]
    public string StorageUnit { get; private set; } = string.Empty;
    // Example: Freezer A, Cabinet 3, Shelf B2

    [MaxLength(100)]
    public string ShelfPosition { get; private set; } = string.Empty;

    // Navigation property
    public ICollection<Sample> Samples { get; private set; } = new List<Sample>();

    private StorageLocation() { } // Required for EF

    public StorageLocation(
        string building,
        string room,
        string storageUnit,
        string shelfPosition)
    {
        Building = building;
        Room = room;
        StorageUnit = storageUnit;
        ShelfPosition = shelfPosition;
    }

    public string GetFullLocation()
    {
        return $"{Building} - Room {Room} - {StorageUnit} - {ShelfPosition}";
    }
}