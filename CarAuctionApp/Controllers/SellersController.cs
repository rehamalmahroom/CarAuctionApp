using CarAuctionApp.Data;
using CarAuctionApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;


namespace CarAuctionApp.Controllers
{
    public class SellersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SellersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Sellers
        [Authorize(Roles = "Admin,Seller")]

        public async Task<IActionResult> Index()
        {
            //  return View(await _context.Seller.ToListAsync());
            if (User.IsInRole("Admin"))
            {
                var sellers = _context.Seller
                .Where(s => s.User.FullName != "Admin")
                .ToList();

                return View(sellers);
            }
            else
            {
                // 1️⃣ جلب UserId للي عامل Login
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 2️⃣ جلب Seller المرتبط فيه
            var seller = await _context.Seller
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (seller == null)
                return Unauthorized();

            // 3️⃣ جلب Seller Data الخاصة فيه فقط
            var SellerInfo = await _context.Seller
                .Where(i => i.SellerId == seller.SellerId)
                .ToListAsync();

           
                return View(SellerInfo);
            }
               

        }
        //public class SellerController : Controller
        //{
        //    public IActionResult Index()
        //    {
        //        return View();
        //    }
        //}


        // GET: Sellers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var seller = await _context.Seller
                .FirstOrDefaultAsync(m => m.SellerId == id);
            if (seller == null)
            {
                return NotFound();
            }

            return View(seller);
        }

        // GET: Sellers/Create
        [Authorize(Roles = "Admin,Seller")]

        public IActionResult Create()
        {
            return View();
        }

        // POST: Sellers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SellerId,Name,Phone,Email,Address")] Seller seller)
        {
            if (ModelState.IsValid)
            {
                _context.Add(seller);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(seller);
        }

        // GET: Sellers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var seller = await _context.Seller.FindAsync(id);
            if (seller == null)
            {
                return NotFound();
            }
            return View(seller);
        }

        // POST: Sellers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Seller seller)
        {
            if (id != seller.SellerId)
                return NotFound();

            var dbSeller = await _context.Seller.FindAsync(id);
            if (dbSeller == null)
                return NotFound();

            //if (!ModelState.IsValid)
            //    return View(seller);

            dbSeller.Name = seller.Name;
            dbSeller.Phone = seller.Phone;
            dbSeller.Address = seller.Address;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Sellers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var seller = await _context.Seller
                .FirstOrDefaultAsync(m => m.SellerId == id);
            if (seller == null)
            {
                return NotFound();
            }

            return View(seller);
        }

        // POST: Sellers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var seller = await _context.Seller.FindAsync(id);
            if (seller != null)
            {
                _context.Seller.Remove(seller);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SellerExists(int id)
        {
            return _context.Seller.Any(e => e.SellerId == id);
        }
    }
}
