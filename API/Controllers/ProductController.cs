using API.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ApiAndroidContext _db;

        public ProductController(ApiAndroidContext db)
        {
            _db = db;
        }

        // Lấy danh sách sản phẩm
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _db.Products.ToListAsync();

            return Ok(products);
        }

        // Thêm sản phẩm
        [HttpPost]
        public async Task<IActionResult> Add(Product product)
        {
            _db.Products.Add(product);

            await _db.SaveChangesAsync();

            return Ok(product);
        }

        // Sửa sản phẩm
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id, Product product)
        {
            var item = await _db.Products.FindAsync(id);

            if (item == null)
                return NotFound();

            item.Name = product.Name;
            item.Price = product.Price;
            item.Quantity = product.Quantity;

            await _db.SaveChangesAsync();

            return Ok(item);
        }

        // Xóa sản phẩm
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.Products.FindAsync(id);

            if (item == null)
                return NotFound();

            _db.Products.Remove(item);

            await _db.SaveChangesAsync();

            return Ok();
        }
    }

}
