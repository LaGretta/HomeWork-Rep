using HomeWorkInfrastraction.Models;
using Microsoft.AspNetCore.Mvc;

namespace HomeWorkInfrastraction.ContractRepository;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAll();
    Task<Product> GetById(int id);
    Task Add(Product product);
    Task Update(Product product);
    Task Delete(int id);
}