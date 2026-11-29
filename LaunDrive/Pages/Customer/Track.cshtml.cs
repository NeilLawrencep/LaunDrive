
using LaunDrive.Data;
using LaunDrive.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace LaunDrive.Pages.Customer
{
    public class TrackModel : PageModel
    {
        private readonly LaunDriveDbContext _db;

        public TrackModel(LaunDriveDbContext db)
        {
            _db = db;
        }

        // Tracking number entered by the customer
        [BindProperty]
        [Required(ErrorMessage = "Please enter your tracking number.")]
        public string TrackingNumber { get; set; } = string.Empty;

        // Order found through manual search
        public LaundryOrder? Order { get; private set; }

        // Last order remembered by the browser
        public LaundryOrder? LastOrder { get; private set; }

        // Runs when the customer opens Track Order
        public async Task OnGetAsync()
        {
            await LoadLastOrderAsync();
        }

        // Runs when the customer searches for an order
        public async Task<IActionResult> OnPostAsync()
        {
            await LoadLastOrderAsync();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            string trackingNumber =
                TrackingNumber.Trim().ToUpperInvariant();

            Order = await _db.LaundryOrders
                .AsNoTracking()
                .FirstOrDefaultAsync(order =>
                    order.TrackingNumber == trackingNumber);

            if (Order == null)
            {
                ModelState.AddModelError(
                    nameof(TrackingNumber),
                    "No laundry order found with that tracking number."
                );

                return Page();
            }

            return Page();
        }

        // Retrieve the last order using the saved cookie
        private async Task LoadLastOrderAsync()
        {
            string? lastTrackingNumber =
                Request.Cookies["LaunDriveLastTrackingNumber"];

            if (string.IsNullOrWhiteSpace(lastTrackingNumber))
            {
                return;
            }

            LastOrder = await _db.LaundryOrders
                .AsNoTracking()
                .FirstOrDefaultAsync(order =>
                    order.TrackingNumber == lastTrackingNumber);
        }

        // Allow the customer to clear the remembered order
        public IActionResult OnPostClearLastOrder()
        {
            Response.Cookies.Delete(
                "LaunDriveLastTrackingNumber"
            );

            return RedirectToPage();
        }
    }
}
