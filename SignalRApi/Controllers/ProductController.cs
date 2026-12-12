using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SignalR.BusinessLayer.Abstract;
using SignalR.DataAccessLayer.Concrete;
using SignalR.DtoLayer.ProductDto;
using SignalR.EntityLayer.Entities;


namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]

        public IActionResult ProductList()
        {
            var value = _productService.TGetListAll().Select(item => new ResultProductDto
            {
                ProductID = item.ProductID,
                ProductName = item.ProductName,
                Description = item.Description,
                Price = item.Price,
                ImageURL = item.ImageURL,
                ProductStatus = item.ProductStatus
            }).ToList();
            return Ok(value);
        }

        [HttpGet("GetProductListWithCategory")]
        public IActionResult ProductListWithCategory()
        {
            var values = _productService.GetProductsWithCategories().Select(y => new ResultProductWithCategory
            {
                ProductID = y.ProductID,
                ProductName = y.ProductName,
                Description = y.Description,
                Price = y.Price,
                ImageURL = y.ImageURL,
                ProductStatus = y.ProductStatus,
                CategoryName = y.Category.CategoryName

            }).ToList();
            return Ok(values.ToList());
        }

        [HttpGet("ProductCount")]
        public IActionResult ProductCount()
        {

            return Ok(_productService.TProductCount());
        }  
        
        [HttpGet("ProductCountByHamburger")]
        public IActionResult ProductCountByHamburger()
        {

            return Ok(_productService.TProductCountByCategoryNameHamburger());
        } 
        
        [HttpGet("ProductCountByİçecek")]
        public IActionResult ProductCountByİçecek()
        {

            return Ok(_productService.TProductCountByCategoryNameİçecek());
        } 
        
        [HttpGet("ProductPriceAvg")]
        public IActionResult ProductPriceAvg()
        {

            return Ok(_productService.TProductPriceAvg());
        }
        
        [HttpGet("ProductMaxPrice")]
        public IActionResult ProductMaxPrice()
        {

            return Ok(_productService.TProductNameByMaxPrice());
        }
        
        [HttpGet("ProductMinPrice")]
        public IActionResult ProductMinPrice()
        {

            return Ok(_productService.TProductNameByMinPrice());
        }
          
        [HttpGet("ProductAvgPriceByHamburger")]
        public IActionResult ProductAvgPriceByHamburger()
        {

            return Ok(_productService.TProductAvgPriceByHamburger());
        }

        [HttpPost]

        public IActionResult CreateProduct(CreateProductDto createProductDto)
        {
            _productService.TAdd(new Product()
            {
                Description = createProductDto.Description,
                ProductName = createProductDto.ProductName,
                Price = createProductDto.Price,
                ImageURL = createProductDto.ImageURL,
                ProductStatus = createProductDto.ProductStatus,
                CategoryID = createProductDto.CategoryID
            });
            
            return Ok("Ürünler eklendi");
        }

        [HttpDelete("{id}")]

        public IActionResult DeleteProduct(int id)
        {
            var value = _productService.TGetById(id);
            if (value is null) return NotFound();
            _productService.TDelete(value);
            return Ok("Ürünler silindi");
        }

        [HttpPut]

        public IActionResult UpdateProduct(UpdateProductDto updateProductDto)
        {
            var abc = _productService.TGetById(updateProductDto.ProductID);

            if (abc is null) return NotFound();

            abc.ProductName = updateProductDto.ProductName;
            abc.Description = updateProductDto.Description;
            abc.ImageURL = updateProductDto.ImageURL;
            abc.Price = updateProductDto.Price;
            abc.ProductStatus = updateProductDto.ProductStatus;
            abc.CategoryID = updateProductDto.CategoryID;

            _productService.TUpdate(abc);
            
            return Ok("Ürünler güncellendi");
        }

        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            var value = _productService.TGetById(id);
            return value is null ? NotFound() : Ok(value);
        }
    }



    
}
