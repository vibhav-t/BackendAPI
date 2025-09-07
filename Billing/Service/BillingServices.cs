using Microsoft.EntityFrameworkCore;

namespace BackendAPI.Billing.Service;

public class BillingService(BillingDbContext _context)
{   
    public async Task<IEnumerable<Billing>> GetAllAsync() => await _context.Billings.ToListAsync();

    public async Task<Billing?> GetByIdAsync(Guid id) => await _context.Billings.FindAsync(id);

    public async Task<Billing> CreateAsync(Billing billing)
    {
        _context.Billings.Add(billing);
        await _context.SaveChangesAsync();
        return billing;
    }

    public async Task UpdateAsync(Guid id, Billing updated)
    {
        var existing = await _context.Billings.FindAsync(id);
        if (existing is null) return;

        existing.Quantity = updated.Quantity;
        existing.Total = updated.Total;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var billing = await _context.Billings.FindAsync(id);
        if (billing is null) return;

        _context.Billings.Remove(billing);
        await _context.SaveChangesAsync();
    }
}
