using Microsoft.AspNetCore.Authorization;
using CMS.Data;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Backend.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var data = _context.Customers.ToList();
            return View(data);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CMS.Data.Entities.Customer model)
        {
            if (ModelState.IsValid)
            {
                if (_context.Customers.Any(x => x.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "Email đã tồn tại!");
                    return View(model);
                }

                _context.Customers.Add(model);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public IActionResult Edit(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        [HttpPost]
        public IActionResult Edit(int id, CMS.Data.Entities.Customer model)
        {
            if (id != model.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                var existing = _context.Customers.Find(id);
                if (existing == null) return NotFound();

                if (_context.Customers.Any(x => x.Id != id && x.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "Email đã được người khác sử dụng!");
                    return View(model);
                }

                existing.FullName = model.FullName;
                existing.Email = model.Email;
                existing.Phone = model.Phone;
                existing.Address = model.Address;
                
                if (!string.IsNullOrEmpty(model.Password))
                {
                    existing.Password = model.Password;
                }

                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
