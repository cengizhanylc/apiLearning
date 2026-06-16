using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webApi.Models;
using webApi.Servicies;
using AutoMapper;
using webApi.Filters;

namespace wepApi.Controllers
{

    [Route("api/[controller]/[action]")]
    [ServiceFilter(typeof(ApiKeyAuthorizationFilter))]
    [ServiceFilter(typeof(ResourceLogFilter))]
    [ServiceFilter(typeof(ActionLogFilter))]
    [ServiceFilter(typeof(WrapResponseFilter))]
    //[TypeFilter(typeof(ApiKeyAuthorizationFilter))]
    [ApiController]
    public class productController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public productController(IProductService productService, IMapper mapper)
        {
            _productService = productService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            try
            {
                var products = await _productService.GetAllProductsAsync();
                return Ok(products);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAllFilteredSorted(
                    [FromQuery] int page = 1,
                    [FromQuery] int pageSize = 10, 
                    [FromQuery] string? sortBy = null, 
                    [FromQuery] string? search = null)
        {
            try
            {
                var products = await _productService.GetPagedFilteredSortedAsync(page, pageSize, sortBy, search);
                return Ok(products);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            
            if(id <= 0) 
                throw new ArgumentException("Geçersiz ID");

            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) 
                    return NotFound();  

            return Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult> Add(ProductSaveDto product)
        {
            try
            {
                await _productService.AddProductAsync(product);
                return CreatedAtAction(nameof(GetById),product);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, ProductSaveDto product)
        {
            try
            { 
                await _productService.UpdateProductAsync(id, product);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _productService.DeleteProductAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}