using CarAuctionApp.Data;
using CarAuctionApp.Models;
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
    public class ItemsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
     

        public ItemsController(ApplicationDbContext context, IWebHostEnvironment env  )
        {
            _context = context;
            _env = env;
        }

        // GET: Items
        [Authorize(Roles = "Admin,Seller,Buyer")]

        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                return View(await _context.Item.ToListAsync());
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

                // 3️⃣ جلب Items الخاصة فيه فقط
                var items = await _context.Item
                    .Where(i => i.SellerId == seller.SellerId)
                    .ToListAsync();

                return View(items);
            }
        }

        // GET: Items/Details/5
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

        // GET: Items/Create
        [Authorize(Roles = "Admin,Seller")]
        public IActionResult Create()
        {
           // ViewData["SellerId"] = new SelectList(_context.Seller, "SellerId", "Email");
            return View();
        }

        //// POST: Items/Create
        //// To protect from overposting attacks, enable the specific properties you want to bind to.
        //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("ItemId,Title,Description,StartPrice,StartDate,EndDate,Status,ImageUrl,SellerId")] Item item, IFormFile ImageURL)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _context.Add(item);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    ViewData["SellerId"] = new SelectList(_context.Seller, "SellerId", "Email", item.SellerId);
        //    return View(item);
        //}

        [HttpPost]
        [Authorize(Roles = "Seller")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
        [Bind("ItemId,Title,Description,StartPrice,StartDate,EndDate,Status")] Item item,
        IFormFile ImageUrl)
        {
            if (ModelState.IsValid)
            {
                //  تحديد Seller تلقائيًا
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                var seller = await _context.Seller
                    .FirstOrDefaultAsync(s => s.UserId == userId);

                if (seller == null)
                    return Unauthorized();

                item.SellerId = seller.SellerId;

                //  رفع الصورة
                if (ImageUrl != null && ImageUrl.Length > 0)
                {
                    var uploadFolder = Path.Combine(_env.WebRootPath, "Files");
                    if (!Directory.Exists(uploadFolder))
                        Directory.CreateDirectory(uploadFolder);

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageUrl.FileName);
                    var filePath = Path.Combine(uploadFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageUrl.CopyToAsync(stream);
                    }

                    item.ImageUrl = "/Files/" + fileName;
                }

                _context.Item.Add(item);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(item);
        }




        // GET: Items/Edit/5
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
            ViewData["SellerId"] = new SelectList(_context.Seller, "SellerId", "Email", item.SellerId);
            return View(item);
        }




        //// POST: Items/Edit/5
        //// To protect from overposting attacks, enable the specific properties you want to bind to.
        //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, [Bind("ItemId,Title,Description,StartPrice,StartDate,EndDate,Status,ImageUrl,SellerId")] Item item)
        //{
        //    if (id != item.ItemId)
        //    {
        //        return NotFound();
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            _context.Update(item);
        //            await _context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!ItemExists(item.ItemId))
        //            {
        //                return NotFound();
        //            }
        //            else
        //            {
        //                throw;
        //            }
        //        }
        //        return RedirectToAction(nameof(Index));
        //    }
        //    ViewData["SellerId"] = new SelectList(_context.Seller, "SellerId", "Email", item.SellerId);
        //    return View(item);
        //}


        [HttpPost]
        [Authorize(Roles = "Seller")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Item item, IFormFile ImageUrl)
        {
            if (id != item.ItemId)
            {
                return NotFound();
            }


            if (ModelState.IsValid)
            {
                try
                {
                    //  تحديد Seller تلقائيًا
                    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                    var seller = await _context.Seller
                        .FirstOrDefaultAsync(s => s.UserId == userId);

                    if (seller == null)
                        return Unauthorized();

                    item.SellerId = seller.SellerId;

                    // Load the existing item (to keep old image if needed)
                    var existingItem = await _context.Item.AsNoTracking()
                                            .FirstOrDefaultAsync(x => x.ItemId == id);

                    if (existingItem == null)
                        return NotFound();

                    // إذا المزاد Active امنع تعديل السعر
                    if (existingItem.Status == "Active")
                    {
                        item.StartPrice = existingItem.StartPrice;
                    }


                    // If user uploaded a new image
                    if (ImageUrl != null && ImageUrl.Length > 0)
                    {
                        var uploadFolder = Path.Combine(_env.WebRootPath, "Files");

                        if (!Directory.Exists(uploadFolder))
                        {
                            Directory.CreateDirectory(uploadFolder);
                        }

                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageUrl.FileName);
                        var filePath = Path.Combine(uploadFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await ImageUrl.CopyToAsync(stream);
                        }

                        // Save new image path
                        item.ImageUrl = "/Files/" + fileName;
                    }
                    else
                    {
                        // No new image → Keep old one
                        item.ImageUrl = existingItem.ImageUrl;
                    }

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

            ViewData["SellerId"] = new SelectList(_context.Seller, "SellerId", "Email", item.SellerId);
            return View(item);
        }


        // GET: Items/Delete/5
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

        // POST: Items/Delete/5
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
