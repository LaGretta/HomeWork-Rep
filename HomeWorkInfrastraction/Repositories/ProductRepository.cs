using HomeWorkInfrastraction.BaseDb;
using HomeWorkInfrastraction.ContractRepository;
using HomeWorkInfrastraction.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeWorkInfrastraction.Repositories;

public class ProductRepository: IProductRepository
{
    private AppDbContext _context;
    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<Product>> GetAll()
    {
        return await _context.Products.ToListAsync();
    }
    public async Task<Product> GetById(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task Add(Product product)
    {
        _context.Add(product);
        await _context.SaveChangesAsync();
    }
    public async Task Update(Product product)
    {
        _context.Update(product);
        await _context.SaveChangesAsync();
        
    }
    public async Task Delete(int id)
    {
        var delete = await _context.Products.FindAsync(id);
        if (delete != null) 
        {
            _context.Remove(delete);
            await _context.SaveChangesAsync();
        }
    }
}