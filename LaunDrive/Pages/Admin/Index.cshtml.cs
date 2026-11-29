
using LaunDrive.Data;
using LaunDrive.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace LaunDrive.Pages.Admin
{
    public class IndexModel : PageModel
    {
        private readonly LaunDriveDbContext _db;

        public IndexModel(LaunDriveDbContext db)
        {
            _db = db;
        }

        public int TotalOrders { get; private set; }
        public int PendingOrders { get; private set; }
        public int InProgressOrders { get; private set; }
        public int CompletedOrders { get; private set; }
        public int UnpaidOrders { get; private set; }

        public List<LaundryOrder> RecentOrders { get; private set; }
            = new();

        public async Task OnGetAsync()
        {
            // Count all orders
            TotalOrders = await _db.LaundryOrders.CountAsync();

            // Count pending orders
            PendingOrders = await _db.LaundryOrders
                .CountAsync(order => order.OrderStatus == "Pending");

            // Count orders currently being processed
            InProgressOrders = await _db.LaundryOrders
                .CountAsync(order =>
                    order.OrderStatus != "Pending" &&
                    order.OrderStatus != "Completed");

            // Count completed orders
            CompletedOrders = await _db.LaundryOrders
                .CountAsync(order => order.OrderStatus == "Completed");

            // Count unpaid orders
            UnpaidOrders = await _db.LaundryOrders
                .CountAsync(order => order.PaymentStatus == "Unpaid");

            // Retrieve the five most recent orders
            RecentOrders = await _db.LaundryOrders
                .AsNoTracking()
                .OrderByDescending(order => order.CreatedAt)
                .ThenByDescending(order => order.LaundryOrderId)
                .Take(5)
                .ToListAsync();
        }
    }
}
