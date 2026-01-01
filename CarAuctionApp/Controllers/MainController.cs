using CarAuctionApp.Data;
using CarAuctionApp.Models;
using CarAuctionApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarAuctionApp.Controllers
{
    public class MainController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MainController (ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult HomePage()
        {

            UpdateAuctionStatuses();

            var activeItems = _context.Item
        .Where(i => i.Status == "Active")
        .Include(i => i.Bids)
        .Include(i => i.Seller)
        .ToList();

            var model = new HomeIndexViewModel
            {
                ActiveItems = activeItems,

                UpcomingItems = _context.Item
                    .Where(i => i.Status == "Pending" && i.StartDate > DateTime.Now)
                    .Include(i => i.Bids)
                    .Include(i => i.Seller)
                    .ToList(),

                ClosedItems = _context.Item
                    .Where(i => i.Status == "Closed")
                    .Include(i => i.Bids)
                    .ToList(),

                HotItem = activeItems
                    .OrderByDescending(i => i.Bids.Count)
                    .FirstOrDefault()
            };

            // جلب كل المشترين وتخزينهم في ViewBag لاستخدامهم في الصفحة
            ViewBag.Buyers = _context.Buyer.ToList();

            // تمرير الـ ViewModel للـ View
            return View(model);
        }

        public IActionResult AddMessage()
        {
            return View();
        }

        public IActionResult AboutUs()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddMessage(Messages m)
        {
            if (ModelState.IsValid)
            {
                _context.Messages.Add(m);
                _context.SaveChanges();
                return RedirectToAction("HomePage");
             }

            return View(m);
        }
        private void UpdateAuctionStatuses()
        {
            var now = DateTime.Now;

            // 1️⃣ إغلاق المزادات المنتهية
            var expiredItems = _context.Item
                .Where(i => i.Status == "Active" && i.EndDate <= now)
                .ToList();

            foreach (var item in expiredItems)
            {
                item.Status = "Closed";
            }

            // 2️⃣ تفعيل المزادات التي حان وقتها
            var pendingItems = _context.Item
                .Where(i => i.Status == "Pending" && i.StartDate <= now)
                .ToList();

            foreach (var item in pendingItems)
            {
                item.Status = "Active";
            }

            // 3️⃣ حفظ التغييرات مرة واحدة فقط
            if (expiredItems.Any() || pendingItems.Any())
            {
                _context.SaveChanges();
            }
        }


        // GET: All Messages
        public IActionResult AdminMesseges()
        {
            var messages = _context.Messages
                                   .OrderByDescending(m => m.Id)
                                   .ToList();
            return View(messages);
        }

        // GET: All Messages/Details/5
        public IActionResult MessageDetails(int id)
        {
            var message = _context.Messages.Find(id);
            if (message == null)
            {
                return NotFound();
            }

           
            return View(message);
        }


    }
}
