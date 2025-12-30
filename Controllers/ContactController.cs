using Microsoft.AspNetCore.Mvc;
using JuiFoundation.Data;
using JuiFoundation.Models;

namespace JuiFoundation.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult Submit(Contact contact)
        {
            if (ModelState.IsValid)
            {
                _context.Contacts.Add(contact);
                _context.SaveChanges();
                ViewBag.Message = "Thank you for your message!";
            }
            return View("Index");
        }
    }
}