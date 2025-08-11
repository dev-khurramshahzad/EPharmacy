using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EPharmacy.Models;

namespace EPharmacy.Controllers
{
    public class AdmOrderItemsController : Controller
    {
        private readonly DbEpharmacyContext _context;

        public AdmOrderItemsController(DbEpharmacyContext context)
        {
            _context = context;
        }

        // GET: AdmOrderItems
        public async Task<IActionResult> Index()
        {
            var dbEpharmacyContext = _context.OrderItems.Include(o => o.MedicineF).Include(o => o.OrderF);
            return View(await dbEpharmacyContext.ToListAsync());
        }

        // GET: AdmOrderItems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orderItem = await _context.OrderItems
                .Include(o => o.MedicineF)
                .Include(o => o.OrderF)
                .FirstOrDefaultAsync(m => m.OrderItemId == id);
            if (orderItem == null)
            {
                return NotFound();
            }

            return View(orderItem);
        }

        // GET: AdmOrderItems/Create
        public IActionResult Create()
        {
            ViewData["MedicineFid"] = new SelectList(_context.Medicines, "MedicineId", "MedicineId");
            ViewData["OrderFid"] = new SelectList(_context.Orders, "OrderId", "OrderId");
            return View();
        }

        // POST: AdmOrderItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrderItemId,MedicineFid,Quantity,Price,ImageUrl,Status,OrderFid")] OrderItem orderItem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(orderItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MedicineFid"] = new SelectList(_context.Medicines, "MedicineId", "MedicineId", orderItem.MedicineFid);
            ViewData["OrderFid"] = new SelectList(_context.Orders, "OrderId", "OrderId", orderItem.OrderFid);
            return View(orderItem);
        }

        // GET: AdmOrderItems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orderItem = await _context.OrderItems.FindAsync(id);
            if (orderItem == null)
            {
                return NotFound();
            }
            ViewData["MedicineFid"] = new SelectList(_context.Medicines, "MedicineId", "MedicineId", orderItem.MedicineFid);
            ViewData["OrderFid"] = new SelectList(_context.Orders, "OrderId", "OrderId", orderItem.OrderFid);
            return View(orderItem);
        }

        // POST: AdmOrderItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OrderItemId,MedicineFid,Quantity,Price,ImageUrl,Status,OrderFid")] OrderItem orderItem)
        {
            if (id != orderItem.OrderItemId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(orderItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderItemExists(orderItem.OrderItemId))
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
            ViewData["MedicineFid"] = new SelectList(_context.Medicines, "MedicineId", "MedicineId", orderItem.MedicineFid);
            ViewData["OrderFid"] = new SelectList(_context.Orders, "OrderId", "OrderId", orderItem.OrderFid);
            return View(orderItem);
        }

        // GET: AdmOrderItems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orderItem = await _context.OrderItems
                .Include(o => o.MedicineF)
                .Include(o => o.OrderF)
                .FirstOrDefaultAsync(m => m.OrderItemId == id);
            if (orderItem == null)
            {
                return NotFound();
            }

            return View(orderItem);
        }

        // POST: AdmOrderItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var orderItem = await _context.OrderItems.FindAsync(id);
            if (orderItem != null)
            {
                _context.OrderItems.Remove(orderItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrderItemExists(int id)
        {
            return _context.OrderItems.Any(e => e.OrderItemId == id);
        }
    }
}
