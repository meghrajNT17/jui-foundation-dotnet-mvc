using Microsoft.AspNetCore.Mvc;
using JuiFoundation.Data;
using JuiFoundation.Models;

namespace JuiFoundation.Controllers
{
    public class DonationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DonationController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult Process(Donation donation)
        {
            if (ModelState.IsValid)
            {
                donation.TransactionId = $"TXN{DateTime.Now:yyyyMMddHHmmss}{Random.Shared.Next(1000, 9999)}";
                donation.Status = "Success";
                
                _context.Donations.Add(donation);
                _context.SaveChanges();
                
                return View("Success", donation);
            }
            return View("Index", donation);
        }

        public IActionResult Success() => View();
    }
}