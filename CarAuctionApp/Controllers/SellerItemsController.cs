using CarAuctionApp.Data;
using CarAuctionApp.Models;
using Microsoft.AspNetCore.Identity;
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
    public class SellerItemsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;


        public SellerItemsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: SellerItems
        public async Task<IActionResult> SellerItemsDashboard(string status)
        {
            var userId = _userManager.GetUserId(User);

            // جلب منتجات البائع
            var query = _context.Item
             .Where(i => i.Seller.UserId == userId)
             .Include(i => i.Bids)
            .ThenInclude(b => b.Buyer)
            .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(i => i.Status == status);
            }

            var items = await query.ToListAsync();
            var result = new List<SellerItemBids>();

            foreach (var item in items)
            {
                var highestBid = item.Bids
                    .OrderByDescending(b => b.BidAmount)
                    .FirstOrDefault();

                var vm = new SellerItemBids
                {
                    ItemId = item.ItemId,
                    Title = item.Title,
                    Status = item.Status,
                    StartPrice=item.StartPrice,
                    HighestBidAmount = highestBid?.BidAmount
                };

                if (item.Status == "Closed" && highestBid != null)
                {
                    vm.WinnerName = highestBid.Buyer.Name;
                    vm.WinnerEmail = highestBid.Buyer.Email;
                }

                result.Add(vm);
            }

            ViewBag.SelectedStatus = status;

            return View(result);

        }

        // GET: SellerItems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = await _context.Item
                .Include(i => i.Seller)
                .FirstOrDefaultAsync(m => m.ItemId == id);
            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        // GET: SellerItems/Create
        public IActionResult Create()
        {
            ViewData["SellerId"] = new SelectList(_context.Seller, "SellerId", "SellerId");
            return View();
        }

        // POST: SellerItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ItemId,Title,Description,StartPrice,StartDate,EndDate,Status,ImageUrl,SellerId")] Item item)
        {
            if (ModelState.IsValid)
            {
                _context.Add(item);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SellerId"] = new SelectList(_context.Seller, "SellerId", "SellerId", item.SellerId);
            return View(item);
        }

        // GET: SellerItems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = await _context.Item.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            ViewData["SellerId"] = new SelectList(_context.Seller, "SellerId", "SellerId", item.SellerId);
            return View(item);
        }

        // POST: SellerItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ItemId,Title,Description,StartPrice,StartDate,EndDate,Status,ImageUrl,SellerId")] Item item)
        {
            if (id != item.ItemId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(item);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ItemExists(item.ItemId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["SellerId"] = new SelectList(_context.Seller, "SellerId", "SellerId", item.SellerId);
            return View(item);
        }

        // GET: SellerItems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = await _context.Item
                .Include(i => i.Seller)
                .FirstOrDefaultAsync(m => m.ItemId == id);
            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        // POST: SellerItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Item.FindAsync(id);
            if (item != null)
            {
                _context.Item.Remove(item);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ItemExists(int id)
        {
            return _context.Item.Any(e => e.ItemId == id);
        }
    }
}
