using LabLedgerSystem.Domain.Entities;

namespace LabLedgerSystem.Application.Interfaces;

public interface ISampleService
{
    Task<Sample> CreateSampleAsync(string name, string chemicalFormula, decimal quantity, string unit, DateTime expirationDate, Guid storageLocationId);

    Task<Sample?> GetSampleByIdAsync(Guid id);

    Task<IEnumerable<Sample>> GetAllSamplesAsync();

    Task DeductQuantityAsync(Guid sampleId, decimal amount);

    Task DeactivateSampleAsync(Guid sampleId);
}