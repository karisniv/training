using Microsoft.AspNetCore.Mvc;
using MyWebApiAPP.Services;
using System.Threading.Tasks;
using MyWebApiAPP.Models;
using MyWebApiAPP.DTO;
namespace MyWebApiAPP.Controllers
{
    [ApiController]
    [Route("api/product")]
    public class ProductController: ControllerBase
    {
        private readonly ProductService productService;
       public ProductController(ProductService _productService)
        {
            productService = _productService;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductResponseDTO>>> GetAll(){            
            var all_products = await productService.GetAllProducts();
            //return Ok(all_products);      
            var response = all_products.Select( product => new ProductResponseDTO {
                    Fruit_name = product.Name,
                    Fruit_price = product.Price,
                    Fruit_img = product.Img_Url
                    });
 
            return Ok(response);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponseDTO>> GetById(int id){
            var this_product = await productService.GetProductById(id);
            if(this_product == null)
                return NotFound("Not found");
            var response= new ProductResponseDTO{
                Fruit_name=this_product.Name,
                Fruit_price=this_product.Price,
                Fruit_img=this_product.Img_Url
            };
            return Ok(response);
            }
            [HttpPost]
            public async Task<IActionResult> Create([FromBody] Product product){
                if(!ModelState.IsValid){
                return BadRequest(ModelState);
                }
                var createdProduct=await productService.AddProduct(product);
                return Ok(createdProduct);
            }
          
        }
    }