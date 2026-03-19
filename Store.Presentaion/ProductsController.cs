using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Store.Service.Abstraction;
using Store.Service.Abstraction.Products;
using Store.Shared.Dtos;
using Store.Shared.ErrorsModels;
using Store.Shared.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Presentaion
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController(IServiceManger serviceManger) : ControllerBase
    {
        [HttpGet ]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PaginetionResponse<ProductToResponse>))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorDetails))]
        [Cashe]
        
        public async Task<IActionResult> GetAllProducts([FromQuery]ProductPramatar Params )
        {
            var products = await serviceManger.ProductService.GetAllProductAsync(Params);

            var count = await serviceManger.ProductService.CountAsync(Params);

            var result = new PaginetionResponse<ProductToResponse>(Params.pageIndex, Params.Pagelimit, count, products);

            return Ok(result);
        }

        [HttpGet("brands")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<BrandTypeToResponse>) )]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorDetails))]
        public async Task<IActionResult> GetAllBrands()
        {
            var result = await serviceManger.ProductService.GetAllBrandAsync();
            
            return Ok(result);
        }

        [HttpGet("types")]
        [ProducesResponseType(StatusCodes.Status200OK, Type =typeof(IEnumerable<BrandTypeToResponse>) )]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorDetails))]
        public async Task<IActionResult> GetAllTypes()
        {
            var result = await serviceManger.ProductService.GetAllTypeAsync();
            if (result is null) return BadRequest();
            return Ok(result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ProductToResponse))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorDetails))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ErrorDetails))]
        public async Task<IActionResult> GetProductById(int? id)
        {
            if (id is null) return BadRequest();

            var result = await serviceManger.ProductService.GetByIdAsync(id.Value);
            
            return Ok(result);
        }
    }
}
