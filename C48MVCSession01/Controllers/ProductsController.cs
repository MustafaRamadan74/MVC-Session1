using Microsoft.AspNetCore.Mvc;
using C48MVCSession01.Models;

namespace C48MVCSession01.Controllers
{
    [Route("Test")]
    public class ProductsController : Controller
    {
        #region Action And ActionResult
        [HttpGet("")]
        public IActionResult Index()
        {
            return View();
        }

        #region Get Products
        [HttpGet("GetProducts")]
        public JsonResult GetProducts()
        {
            var products = new List<Product>()
            {
                new Product() { Id = 10, Name = "Laptop" },
                new Product() { Id = 20, Name = "Mobile" }
            };
            return Json(products);
        }
        #endregion

        #region GetProductsById
        [HttpGet("GetProductById/{id?}")]
        public IActionResult GetProductById(int Id)
        {
            if (Id < 0)
                return BadRequest();
            else if (Id == 0)
                return RedirectToAction(nameof(Index));
            else if (Id < 10)
                return NotFound();
            else
                return Json(new Product() { Id = Id, Name = "Laptop" });
        }
        #endregion

        [HttpGet("RedirectAction")]
        public IActionResult RedirectAction()
        {
            return Redirect("https://docs.google.com/presentation/");
        }

        [HttpGet("FileAction")]
        public IActionResult FileAction()
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes("wwwroot/Files/Linq.Pdf");
            return File(fileBytes, "application/pdf", "sample.pdf");
        }
        #endregion

        #region Routing
        [HttpGet("json")]
        public IActionResult JsonAction()
        {
            return Json("Hello From Json  Ation");
        }

        [HttpGet("ProductCode/{Code:int}")]
        public IActionResult GetProductByCode(int Code)
        {
            return Json(new Product { Id = Code, Name = "Product01" });
        }
        #endregion

        #region Model Binding
        [HttpGet("Search")]
        public IActionResult Search(ProductsFilter filter)
        {
            return View();
        }

        [HttpGet("GetById")]
        public IActionResult GetById([FromQuery] int id, [FromQuery(Name = "id2")] int otherId)
        {
            return Json(new { source = "Query", id, otherId });
        }
        #endregion
    }
}
