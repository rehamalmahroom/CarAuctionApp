using CarAuctionApp.Data;
using CarAuctionApp.Models;
using CarAuctionApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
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
    public class BiddingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BiddingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult CheckLoginAndRedirect(int id)
        {
            if (!User.Identity.IsAuthenticated)
            {
                // لو مش عامل login، خليه يروح على صفحة Login
                return Redirect("/Identity/Account/Login");
            }

            // لو عامل login، خليه يروح على صفحة ActiveAuction الخاصة بالـ item
            return RedirectToAction("Index","Biddings", new { id = id });
        }


        [Authorize(Roles = "Admin,Buyer")]
        public IActionResult Index(int id = 0)
        {
            // تحديث المزادات المنتهية
            var expiredItems = _context.Item
                .Where(i => i.Status == "Active" && i.EndDate <= DateTime.Now)
                .ToList();

            foreach (var item in expiredItems)
                item.Status = "Closed";

            if (expiredItems.Any())
                _context.SaveChanges();

            var model = new ActiveAuctionViewModel
            {
                Buyers = _context.Buyer.ToList()
            };

            if (id != 0)
            {
                model.SelectedItems = _context.Item
                    .Where(i => i.ItemId == id && i.Status == "Active")
                    .Include(i => i.Bids)
                    .Include(i => i.Seller)
                    .FirstOrDefault();

                if (model.SelectedItems == null)
                    return NotFound();
            }
            else
            {
                model.ActiveItems = _context.Item
                    .Where(i => i.Status == "Active")
                    .Include(i => i.Bids)
                    .Include(i => i.Seller)
                    .ToList();
            }

            return View(model);
        }


        //// GET: Biddings
        //public async Task<IActionResult> Index()
        //{
        //    var applicationDbContext = _context.Bidding.Include(b => b.Buyer).Include(b => b.Item);
        //    return View(await applicationDbContext.ToListAsync());
        //}

        // GET: Biddings/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var item = _context.Item
                .Include(i => i.Seller)
                .Include(i => i.Bids)
                    .ThenInclude(b => b.Buyer)
                .FirstOrDefault(i => i.ItemId == id);

            if (item == null) return NotFound();

            var model = new AuctionDetailsViewModel
            {
                Item = item,
                Buyers = _context.Buyer.ToList()  // fetch all buyers for dropdown
            };

            return View(model);
        }


        // GET: Biddings/Create
        public IActionResult Create()
        {
            ViewData["BuyerId"] = new SelectList(_context.Buyer, "BuyerId", "Email");
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemId", "Title");
            return View();
        }

        // POST: Biddings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BidId,BidAmount,BidDate,ItemId,BuyerId")] Bidding bidding)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bidding);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BuyerId"] = new SelectList(_context.Buyer, "BuyerId", "Email", bidding.BuyerId);
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemId", "Title", bidding.ItemId);
            return View(bidding);
        }

        // GET: Biddings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bidding = await _context.Bidding.FindAsync(id);
            if (bidding == null)
            {
                return NotFound();
            }
            ViewData["BuyerId"] = new SelectList(_context.Buyer, "BuyerId", "Email", bidding.BuyerId);
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemId", "Title", bidding.ItemId);
            return View(bidding);
        }

        // POST: Biddings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BidId,BidAmount,BidDate,ItemId,BuyerId")] Bidding bidding)
        {
            if (id != bidding.BidId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bidding);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BiddingExists(bidding.BidId))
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
            ViewData["BuyerId"] = new SelectList(_context.Buyer, "BuyerId", "Email", bidding.BuyerId);
            ViewData["ItemId"] = new SelectList(_context.Item, "ItemId", "Title", bidding.ItemId);
            return View(bidding);
        }

        // GET: Biddings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bidding = await _context.Bidding
                .Include(b => b.Buyer)
                .Include(b => b.Item)
                .FirstOrDefaultAsync(m => m.BidId == id);
            if (bidding == null)
            {
                return NotFound();
            }

            return View(bidding);
        }

        // POST: Biddings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bidding = await _context.Bidding.FindAsync(id);
            if (bidding != null)
            {
                _context.Bidding.Remove(bidding);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceBid(int itemId, decimal bidAmount, int buyerId)
        {

            ////  تحديد Seller تلقائيًا
            //var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            //var buyer = await _context.Buyer
            //    .FirstOrDefaultAsync(b => b.UserId == userId);

            //if (buyer == null)
            //    return Unauthorized();

            //buyerId = buyer.BuyerId;

            // load item with bids
            var item = await _context.Item
                .Include(i => i.Bids)
                .FirstOrDefaultAsync(i => i.ItemId == itemId);

            if (item == null || item.Status != "Active" || item.EndDate <= DateTime.Now)
            {
                TempData["Error"] = "Auction is not available.";
                return RedirectToAction("Index"); // or Details
            }

            // current highest (from DB) — protects against race conditions
            var highest = item.Bids?.OrderByDescending(b => b.BidAmount).FirstOrDefault()?.BidAmount ?? item.StartPrice;

            if (bidAmount <= highest)
            {
                TempData["Error"] = $"Your bid must be greater than current highest bid ({highest}).";
                return RedirectToAction("Index"); // or RedirectToAction("Details", new { id = itemId })
            }

            var bidding = new Bidding
            {
                ItemId = itemId,
                BuyerId = buyerId,
                BidAmount = bidAmount,
                BidDate = DateTime.Now
            };

            _context.Bidding.Add(bidding);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Bid placed successfully!";
            return RedirectToAction("Index"); // or RedirectToAction("Details", new { id = itemId })
        }

        [HttpPost]
        public async Task<JsonResult> PlaceBidAjax(int itemId, int buyerId, decimal bidAmount)
        {
            var item = await _context.Item
                                     .Include(i => i.Bids)
                                     .FirstOrDefaultAsync(i => i.ItemId == itemId);

            //  تحديد Seller تلقائيًا
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var buyer = await _context.Buyer
                .FirstOrDefaultAsync(b => b.UserId == userId);

        

            if (item == null)
                return Json(new { success = false, message = "Item not found" });

            decimal lastBid = item.Bids.OrderByDescending(b => b.BidAmount).FirstOrDefault()?.BidAmount ?? item.StartPrice;

            if (bidAmount <= lastBid)
                return Json(new { success = false, message = $"Bid must be greater than last bid ({lastBid})" });

            Bidding newBid = new Bidding
            {
                ItemId = itemId,
                BuyerId = buyer.BuyerId,
                BidAmount = bidAmount,
                BidDate = DateTime.Now
            };

            _context.Bidding.Add(newBid);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Bid placed successfully" });
        }

        public class BidRequest
        {
            public int ItemId { get; set; }
            public decimal BidAmount { get; set; }
        }


        private bool BiddingExists(int id)
        {
            return _context.Bidding.Any(e => e.BidId == id);
        }
    }
}
