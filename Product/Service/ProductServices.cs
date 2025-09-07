using Microsoft.EntityFrameworkCore;

namespace BackendAPI.Product.Service;

public class ProductService(ProductDbContext _context)
{
    public async Task<IEnumerable<Product>> GetAllAsync() => await _context.Products.ToListAsync();

    public async Task<Product?> GetByIdAsync(Guid id) => await _context.Products.FindAsync(id);

    public async Task<Product> CreateAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task UpdateAsync(Guid id, Product updated)
    {
        var existing = await _context.Products.FindAsync(id);
        if (existing is null) return;

        existing.Name = updated.Name;
        existing.Price = updated.Price;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null) return;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }
}
