using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Core.Interfaces;
using Core.Specifications;
using API.RequesrPagination;

namespace API.controller;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IGenericReposatory<Product> Repo) : BaseAPIController


{
   
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts([FromQuery]Productspecparms specparms)
    {
        var spec = new ProductSpecification(specparms);

        // var products = await Repo.ListAsync(spec);
        // var count = await Repo.CountAsync(spec);
        // var pagination=new Pagination<Product>
        // (specparms.pageIndex,specparms.PageSize,count,products);
        //  return Ok(pagination);
         return await CreateResult(Repo, spec, specparms.pageIndex, specparms.PageSize);

    }

    // private async Task<object?> createPageResult(IGenericReposatory<Product> repo, ProductSpecification spec, int pageIndex, int pageSize)
    // {
    //     throw new NotImplementedException();
    // }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        var Product = await Repo.GetbyIdAsync(id);
        if (Product == null)
        {
            return NotFound();
        }
        return Product;
    }
    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct([FromBody] Product product)
    {
             Repo.Add(product);
        if (await Repo.SaveChangesAsync())
        {
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        return product;
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProduct( [FromRoute] int id,[FromBody] Product product)
    {
        if (id != product.Id  || !productExists(id))
        {
            return BadRequest("Invalid product ID");
        }

          Repo.Update(product);
       if(await Repo.SaveChangesAsync())
        {
            return NoContent();
        }

        return BadRequest("Failed to update the product");
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await Repo.GetbyIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        Repo.Delete(product);
        if (await Repo.SaveChangesAsync())
        {
            return NoContent();
        }

        return BadRequest("Failed to update the product");
    }
    [HttpGet("types")]
    public async Task<ActionResult<IReadOnlyList<string>>> GetProductTypes()
    {
        // var types = await Repo.GetTypesAsync();
        //not yett implemented in generic repo
        var spec = new TypeSpecification();
        
        return Ok(await Repo.ListAsync(spec));
    }
    
    private bool productExists(int id)
    {
        return Repo.Exist(id);
    }
}
