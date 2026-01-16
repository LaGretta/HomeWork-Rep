using HomeWorkInfrastraction.BaseDb;
using HomeWorkInfrastraction.ContractRepository;
using HomeWorkInfrastraction.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HomeWorkInfrastraction.Controllers;

[ApiController]
[Route("products")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repository;

    public ProductsController(IProductRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _repository.GetAll());
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await _repository.GetById(id));
    }

    [HttpPost]
    public async Task<IActionResult> Create(Product product)
    {
        var add = _repository.Add(product);
        return Ok(add);
    }

    [HttpPut]
    public async Task<IActionResult> Update(Product product)
    {
        var update = _repository.Update(product);
        return Ok(update);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var delete = _repository.Delete(id);
        return Ok(delete);
    }

}