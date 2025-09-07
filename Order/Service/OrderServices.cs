using Microsoft.EntityFrameworkCore;

namespace BackendAPI.Order.Service;

public class OrderService(OrderDbContext _context)
{
    public async Task<IEnumerable<Order>> GetAllAsync() => await _context.Orders.ToListAsync();

    public async Task<Order?> GetByIdAsync(Guid id) => await _context.Orders.FindAsync(id);

    public async Task<Order> CreateAsync(Order billing)
    {
        _context.Orders.Add(billing);
        await _context.SaveChangesAsync();
        return billing;
    }

    public async Task UpdateAsync(Guid id, Order updated)
    {
        var existing = await _context.Orders.FindAsync(id);
        if (existing is null) return;

        existing.Name = updated.Name;
        existing.Description = updated.Description;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var billing = await _context.Orders.FindAsync(id);
        if (billing is null) return;

        _context.Orders.Remove(billing);
        await _context.SaveChangesAsync();
    }
}
