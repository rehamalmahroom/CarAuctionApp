using CarAuctionApp.Data;
using CarAuctionApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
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
    public class BuyersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BuyersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Buyer

        [Authorize(Roles = "Admin,Buyer")]
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                return View(await _context.Buyer.ToListAsync());
            }
            else
            {
                // 1️⃣ جلب UserId للي عامل Login
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 2️⃣ جلب Buyer Data المرتبط فيه
            var buyer = await _context.Buyer
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (buyer == null)
                return Unauthorized();

            // 3️⃣ جلب Buyer Data الخاصة فيه فقط
            var BuyerInfo = await _context.Buyer
                .Where(i => i.BuyerId == buyer.BuyerId)
                .ToListAsync();

           
                return View(BuyerInfo);
            }
        }

        //public class BuyerController : Controller
        //{
        //    public IActionResult Index()
        //    {
        //        return View();
        //    }
        //}


        // GET: Buyers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var buyer = await _context.Buyer
                .FirstOrDefaultAsync(m => m.BuyerId == id);
            if (buyer == null)
            {
                return NotFound();
            }

            return View(buyer);
        }

        // GET: Buyers/Create
        [Authorize(Roles = "Admin,Buyer")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Buyers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BuyerId,Name,Phone,Email,Address")] Buyer buyer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(buyer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(buyer);
        }

        // GET: Buyers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var buyer = await _context.Buyer.FindAsync(id);
            if (buyer == null)
            {
                return NotFound();
            }
            return View(buyer);
        }

        // POST: Buyers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Buyer buyer)
        {
            if (id != buyer.BuyerId)
                return NotFound();

            var dbBuyer = await _context.Buyer.FindAsync(id);
            if (dbBuyer == null)
                return NotFound();

            //if (!ModelState.IsValid)
            //    return View(buyer);

            dbBuyer.Name = buyer.Name;
            dbBuyer.Phone = buyer.Phone;
            dbBuyer.Address = buyer.Address;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        // GET: Buyers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var buyer = await _context.Buyer
                .FirstOrDefaultAsync(m => m.BuyerId == id);
            if (buyer == null)
            {
                return NotFound();
            }

            return View(buyer);
        }

        // POST: Buyers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var buyer = await _context.Buyer.FindAsync(id);
            if (buyer != null)
            {
                _context.Buyer.Remove(buyer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Bid(int itemId)
        {
            var item = _context.Item
                .Include(i => i.Bids)
                .FirstOrDefault(i => i.ItemId == itemId);

            if (item == null) return NotFound();

            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> BidAsync(int itemId, decimal amount,int? id)
        {
            var item = _context.Item
                .Include(i => i.Bids)
                .FirstOrDefault(i => i.ItemId == itemId);

            if (item == null) return NotFound();

            var highest = item.Bids.Any() ? item.Bids.Max(b => b.BidAmount) : item.StartPrice;

            if (amount <= highest)
            {
                TempData["Error"] = "Your bid must be higher than current highest bid.";
                return RedirectToAction("Bid", new { itemId });
            }
            var buyer = await _context.Buyer.FindAsync(id);

            _context.Bidding.Add(new Bidding
            {
                ItemId = itemId,
                BidAmount = amount,

                BuyerId = buyer.BuyerId, // will replace with real auth later
                BidDate = DateTime.Now
            });
            
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        //المزادات اللي فاز فيها المشتري
        public async Task<IActionResult> BuyerWinningBids(
            DateTime? fromDate,
            DateTime? toDate,
            decimal? minPrice,
            decimal? maxPrice)
        {
            var userId = _userManager.GetUserId(User);

            var bids = await _context.Bidding
                .Include(b => b.Item)
                    .ThenInclude(i => i.Seller)
                .Where(b =>
                    b.Buyer.UserId == userId &&
                    b.Item.Status == "Closed"
                )
                .ToListAsync();

            var winningBids = bids
                .GroupBy(b => b.ItemId)
                .Select(g => g.OrderByDescending(b => b.BidAmount).First())
                .AsQueryable();

            // Filters
            if (fromDate.HasValue)
                winningBids = winningBids.Where(b => b.Item.EndDate >= fromDate);

            if (toDate.HasValue)
                winningBids = winningBids.Where(b => b.Item.EndDate <= toDate);

            if (minPrice.HasValue)
                winningBids = winningBids.Where(b => b.BidAmount >= minPrice);

            if (maxPrice.HasValue)
                winningBids = winningBids.Where(b => b.BidAmount <= maxPrice);

            var result = winningBids
                .Select(b => new BuyerWinningBid
                {
                    ItemId = b.ItemId,
                    ItemTitle = b.Item.Title,
                    WinningBidAmount = b.BidAmount,
                    EndDate = b.Item.EndDate,
                    SellerName = b.Item.Seller.Name,
                    SellerEmail = b.Item.Seller.Email
                })
                .ToList();

            return View(result);
        }

        //المزادات اللي شارك فيها المشتري مفتوحه او مغلقة
        public async Task<IActionResult> MyAuctions()
        {
            var userId = _userManager.GetUserId(User);

            // 1️⃣ جميع المزايدات الخاصة بالمشتري
            var myBids = await _context.Bidding
            .Include(b => b.Item)
            .Include(b => b.Buyer)   // 👈 مهم جدًا
            .Where(b => b.Buyer.UserId == userId)
            .ToListAsync();

            // 2️⃣ تجميع حسب المنتج
            var result = myBids
                .GroupBy(b => b.ItemId)
                .Select(g =>
                {
                    var highestBid = g
                        .OrderByDescending(b => b.BidAmount)
                        .First();

                    var yourLastBid = g
                        .OrderByDescending(b => b.BidDate)
                        .First();

                    return new BuyerAuctionTracking
                    {
                        ItemId = highestBid.ItemId,
                        ItemTitle = highestBid.Item?.Title,
                        Status = highestBid.Item?.Status,
                        EndDate = highestBid.Item?.EndDate ?? DateTime.MinValue,
                        HighestBid = highestBid.BidAmount,
                        YourLastBid = yourLastBid.BidAmount,
                        IsLeading = highestBid.Buyer != null &&
                         highestBid.Buyer.UserId == userId
                    };
                })
                .OrderBy(i => i.Status == "Active" ? 0 : 1)
                .ThenBy(i => i.EndDate)
                .ToList();

            return View(result);
        }


        private bool BuyerExists(int id)
        {
            return _context.Buyer.Any(e => e.BuyerId == id);
        }
    }
}
