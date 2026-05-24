//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using WebApplicationMVC.Data;
//using WebApplicationMVC.Models;

//namespace WebApplicationMVC.Controllers
//{
//    public class PatientMovementController : Controller
//    {
//        private readonly AppDbContext _context;

//        public PatientMovementController(AppDbContext context)
//        {
//            _context = context;
//        }

//        // GET: PatientMovement
//        public async Task<IActionResult> Index()
//        {
//            var movements = await _context.PatientMovements
//                .Include(pm => pm.Patient)
//                .Include(pm => pm.Ward)
//                .OrderByDescending(pm => pm.Date)
//                .ToListAsync();

//            return View(movements);
//        }

//        // GET: PatientMovement/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null) return NotFound();

//            var movement = await _context.PatientMovements
//                .Include(pm => pm.Patient)
//                .Include(pm => pm.Ward)
//                .FirstOrDefaultAsync(m => m.Id == id);

//            if (movement == null) return NotFound();

//            return View(movement);
//        }

//        // GET: PatientMovement/Admit
//        public IActionResult Admit()
//        {
//            ViewData["PatientId"] = new SelectList(_context.Patients, "Id", "FullName");
//            ViewData["WardId"] = new SelectList(_context.Wards, "Id", "Name");
//            return View();
//        }

//        // POST: PatientMovement/Admit
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Admit([Bind("PatientId,WardId,Date")] PatientMovement movement)
//        {
//            if (ModelState.IsValid)
//            {
//                movement.MovementType = "Admission";
//                movement.IsDischarged = false;
//                _context.Add(movement);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }

//            ViewData["PatientId"] = new SelectList(_context.Patients, "Id", "FullName", movement.PatientId);
//            ViewData["WardId"] = new SelectList(_context.Wards, "Id", "Name", movement.WardId);
//            return View(movement);
//        }

//        // GET: PatientMovement/Discharge/5
//        public async Task<IActionResult> Discharge(int? id)
//        {
//            if (id == null) return NotFound();

//            var movement = await _context.PatientMovements
//                .Include(pm => pm.Patient)
//                .Include(pm => pm.Ward)
//                .FirstOrDefaultAsync(pm => pm.Id == id);

//            if (movement == null) return NotFound();

//            return View(movement);
//        }

//        // POST: PatientMovement/Discharge/5
//        [HttpPost, ActionName("Discharge")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DischargeConfirmed(int id)
//        {
//            var movement = await _context.PatientMovements.FindAsync(id);
//            if (movement != null)
//            {
//                movement.MovementType = "Discharge";
//                movement.IsDischarged = true;
//                movement.Date = DateTime.Now;
//                _context.Update(movement);
//                await _context.SaveChangesAsync();
//            }
//            return RedirectToAction(nameof(Index));
//        }

//        // GET: PatientMovement/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null) return NotFound();

//            var movement = await _context.PatientMovements.FindAsync(id);
//            if (movement == null) return NotFound();

//            ViewData["PatientId"] = new SelectList(_context.Patients, "Id", "FullName", movement.PatientId);
//            ViewData["WardId"] = new SelectList(_context.Wards, "Id", "Name", movement.WardId);
//            return View(movement);
//        }

//        // POST: PatientMovement/Edit/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("Id,PatientId,WardId,MovementType,Date,IsDischarged")] PatientMovement movement)
//        {
//            if (id != movement.Id) return NotFound();

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(movement);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!_context.PatientMovements.Any(e => e.Id == id)) return NotFound();
//                    else throw;
//                }
//                return RedirectToAction(nameof(Index));
//            }

//            ViewData["PatientId"] = new SelectList(_context.Patients, "Id", "FullName", movement.PatientId);
//            ViewData["WardId"] = new SelectList(_context.Wards, "Id", "Name", movement.WardId);
//            return View(movement);
//        }
//    }
//}
