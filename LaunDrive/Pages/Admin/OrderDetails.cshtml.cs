
using LaunDrive.Data;
using LaunDrive.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace LaunDrive.Pages.Admin
{
    public class OrderDetailsModel : PageModel
    {
        private readonly LaunDriveDbContext _db;

        public OrderDetailsModel(LaunDriveDbContext db)
        {
            _db = db;
        }

        // The order we're viewing or updating
        public LaundryOrder? Order { get; private set; }

        // Values selected by the Admin
        [BindProperty]
        public string SelectedStatus { get; set; } = string.Empty;

        [BindProperty]
        public string SelectedPaymentStatus { get; set; } = string.Empty;

        // Valid laundry statuses for this order
        public List<string> AvailableStatuses { get; private set; }
            = new();

        // Load the selected order
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Order = await _db.LaundryOrders
                .AsNoTracking()
                .FirstOrDefaultAsync(order =>
                    order.LaundryOrderId == id.Value);

            if (Order == null)
            {
                return NotFound();
            }

            PrepareStatuses();

            SelectedStatus = Order.OrderStatus;
            SelectedPaymentStatus = Order.PaymentStatus;

            return Page();
        }

        // Save changes made by the Admin
        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Order = await _db.LaundryOrders
                .FirstOrDefaultAsync(order =>
                    order.LaundryOrderId == id.Value);

            if (Order == null)
            {
                return NotFound();
            }

            PrepareStatuses();

            // Validate the selected laundry status
            if (!AvailableStatuses.Contains(SelectedStatus))
            {
                ModelState.AddModelError(
                    "",
                    "Please select a valid laundry status."
                );
            }

            // Validate the selected payment status
            if (SelectedPaymentStatus != "Paid" &&
                SelectedPaymentStatus != "Unpaid")
            {
                ModelState.AddModelError(
                    "",
                    "Please select a valid payment status."
                );
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Update order information
            Order.OrderStatus = SelectedStatus;
            Order.PaymentStatus = SelectedPaymentStatus;

            // Save changes to SQL Server
            await _db.SaveChangesAsync();

            // Return to the updated order details
            return RedirectToPage(
                new { id = Order.LaundryOrderId }
            );
        }

        // Prepare the valid stages for this order
        private void PrepareStatuses()
        {
            AvailableStatuses = new List<string>
            {
                "Pending",
                "Picked Up"
            };

            // Washing and drying only apply
            // to orders that include Wash
            if (Order?.Wash == true)
            {
                AvailableStatuses.Add("Washing");
                AvailableStatuses.Add("Drying");
            }

            AvailableStatuses.Add("Ready for Delivery");
            AvailableStatuses.Add("Out for Delivery");
            AvailableStatuses.Add("Completed");
        }
    }
}
