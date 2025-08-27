//using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Modelvalidation.Models;

namespace Modelvalidation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private static List<Product> _products = new List<Product>();
        [HttpGet("getAll")]
        public ActionResult <Product> Get()
        {
            return Ok(_products);
        }

        [HttpPost]

        public ActionResult<Product> Create([FromBody] Product product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            product.Id = _products.Count + 1;
           _products.Add(product);
            return CreatedAtAction(nameof(Get),new {Id=product.Id},product);
            
        }
    }
}
