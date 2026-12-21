
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WickedAdventures.Data;
using WickedAdventures.Models;

public class BookingsController : Controller
{
    private readonly WickedAdventuresContext _context;

    // MG - Added method to populate the AdventureType dropdown list in the Create and Edit views with Risky Rollercoaster as the default selected option.
    private const string DefaultAdventureType = "Risky Rollercoaster";
    private async Task PopulateAdventureTypesAsync(string? selected = null)
    {
        var items = await _context.AdventureType
            .AsNoTracking()
            .OrderBy(a => a.Name == DefaultAdventureType ? 0 : 1)
            .ThenBy(a => a.Name)
            .ToListAsync();

        // Keeps Edit.cshtml working with SelectList
        ViewBag.AdventureTypes = new SelectList(items.Select(a => a.Name), selected);

        // Keeps Create.cshtml working with both Name and Price in the same order
        ViewBag.AdventureType = items;
    }
    public BookingsController(WickedAdventuresContext context)
    {
        _context = context;
    }

    // GET: BOOKINGS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Booking.ToListAsync());
    }

    // GET: BOOKINGS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await _context.Booking
            .FirstOrDefaultAsync(m => m.Id == id);
        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }

    // GET: BOOKINGS/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.AdventureType = await _context.AdventureType
            .OrderBy(a => a.Name)
            .ToListAsync();

        await PopulateAdventureTypesAsync();
        return View();
    }

    // POST: BOOKINGS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CustomerRef,BookingDate,AdventureType")] Booking booking)
    {
        var selectedAdventure = await _context.AdventureType
            .FirstOrDefaultAsync(a => a.Name == booking.AdventureType);

        if (selectedAdventure == null)
        {
            ModelState.AddModelError(nameof(Booking.AdventureType), "Please select a valid adventure type.");
        }
        else
        {
            booking.Price = selectedAdventure.Price;
            ModelState.Remove(nameof(Booking.Price));
        }

        if (ModelState.IsValid)
        {
            _context.Add(booking);
            await _context.SaveChangesAsync();
            //return RedirectToAction(nameof(Index));
            return RedirectToAction("Index", "Home"); //MG - redirect to the site home page instead of the bookings index page
            
        }


        /* ViewBag.AdventureType = await _context.AdventureType
            .OrderBy(a => a.Name)
            .ToListAsync(); */

        await PopulateAdventureTypesAsync(booking.AdventureType); //MG populate the dropdown with this.
        return View(booking);
    }

    // GET: BOOKINGS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await _context.Booking.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }
        await PopulateAdventureTypesAsync(booking.AdventureType);
        return View(booking);
    }

    // POST: BOOKINGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,CustomerRef,BookingDate,AdventureType,Price")] Booking booking)
    {
        if (id != booking.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(booking);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookingExists(booking.Id))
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
        return View(booking);
    }

    // GET: BOOKINGS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await _context.Booking
            .FirstOrDefaultAsync(m => m.Id == id);
        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }

    // POST: BOOKINGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var booking = await _context.Booking.FindAsync(id);
        if (booking != null)
        {
            _context.Booking.Remove(booking);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool BookingExists(int? id)
    {
        return _context.Booking.Any(e => e.Id == id);
    }
}
