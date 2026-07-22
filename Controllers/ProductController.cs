using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using WebApplication7.Models;

namespace WebApplication7.Controllers
{
    // [Authorize] ensures no one can access these actions without logging in first
    [Authorize]
    public class ProductController : Controller
    {
        private readonly AppDbContext _db;

        public ProductController(AppDbContext db)
        {
            _db = db;
        }

        // Helper method to extract the logged-in User's ID cleanly
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(userIdClaim, out int id) ? id : 0;
        }

        public IActionResult ShowData()
        {
            return View("showform");
        }

        [HttpPost]
        public IActionResult AddData(Product obj)
        {
            int currentUserId = GetCurrentUserId();

            // Manually bind the logged-in user's ID to the product object
            obj.UserId = currentUserId;


            if (!ModelState.IsValid)
            {
                return View("showform", obj);
            }

            _db.myProducts.Add(obj);
            _db.SaveChanges();
            return RedirectToAction("GetAllData");
        }

        public IActionResult GetAllData()
        {
            int currentUserId = GetCurrentUserId();

            // ONLY fetch products belonging to the logged-in user
            var list = _db.myProducts.Where(p => p.UserId == currentUserId).ToList();
            return View(list);
        }

        public IActionResult Delete(int id)
        {
            int currentUserId = GetCurrentUserId();

            // Security Check: Ensure the product belongs to the current user
            var data = _db.myProducts.FirstOrDefault(a => a.id == id && a.UserId == currentUserId);
            if (data == null)
            {
                return RedirectToAction("GetAllData");
            }
            return View(data);
        }

        [HttpPost]
        public IActionResult Delete(Product abc)
        {
            int currentUserId = GetCurrentUserId();

            var data = _db.myProducts.FirstOrDefault(a => a.id == abc.id && a.UserId == currentUserId);
            if (data == null)
            {
                return NotFound();
            }
            _db.myProducts.Remove(data);
            _db.SaveChanges();
            return RedirectToAction("GetAllData");
        }

        public IActionResult UpdateData(int id)
        {
            int currentUserId = GetCurrentUserId();

            var data = _db.myProducts.FirstOrDefault(a => a.id == id && a.UserId == currentUserId);
            if (data == null)
            {
                return NotFound();
            }
            return View(data);
        }

        [HttpPost]
        public IActionResult UpdateData(Product obj)
        {
            int currentUserId = GetCurrentUserId();

            // Extra safety step: lock the updated entity to the current user context
            obj.UserId = currentUserId;

            _db.myProducts.Update(obj);
            _db.SaveChanges();
            return RedirectToAction("GetAllData");
        }
    }
}