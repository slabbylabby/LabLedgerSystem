

using LabLedgerSystem.Application.Interfaces;
using LabLedgerSystem.Domain.Entities;
using LabLedgerSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LabLedgerSystem.Application.Services;

public class SampleService : ISampleService
{
    private readonly LabLedgerSystemDbContext _context;

    public SampleService(LabLedgerSystemDbContext context)
    {
        _context = context;
    }

    public async Task<Sample> CreateSampleAsync(string name, string chemicalFormula, decimal quantity, string unit, DateTime expirationDate, Guid storageLocationId)
    {
        var sample = new Sample(name, chemicalFormula, quantity, unit, expirationDate, storageLocationId);
        _context.Samples.Add(sample);
        await _context.SaveChangesAsync();
        return sample;
    }

    public async Task<Sample?> GetSampleByIdAsync(Guid id)
    {
        return await _context.Samples
                             .Include(s => s.StorageLocation)
                             .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<Sample>> GetAllSamplesAsync()
    {
        return await _context.Samples
                             .Include(s => s.StorageLocation)
                             .ToListAsync();
    }

    public async Task DeductQuantityAsync(Guid sampleId, decimal amount)
    {
        var sample = await _context.Samples.FindAsync(sampleId);
        if (sample == null) throw new KeyNotFoundException("Sample not found.");

        sample.DeductQuantity(amount);
        await _context.SaveChangesAsync();
    }

    public async Task DeactivateSampleAsync(Guid sampleId)
    {
        var sample = await _context.Samples.FindAsync(sampleId);
        if (sample == null) throw new KeyNotFoundException("Sample not found.");

        sample.Deactivate();
        await _context.SaveChangesAsync();
    }
}