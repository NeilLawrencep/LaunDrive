
using LaunDrive.Data;
using LaunDrive.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace LaunDrive.Pages.Admin
{
    public class OrdersModel : PageModel
    {
        private readonly LaunDriveDbContext _db;

        public OrdersModel(LaunDriveDbContext db)
        {
            _db = db;
        }

        // Stores the laundry orders
        public List<LaundryOrder> Orders { get; set; } = new();

        // Search and filter values
        public string SearchTerm { get; set; } = string.Empty;
        public string StatusFilter { get; set; } = "All";

        public async Task OnGetAsync(
            string? searchTerm,
            string? statusFilter)
        {
            SearchTerm = searchTerm?.Trim() ?? string.Empty;
            StatusFilter = statusFilter ?? "All";

            // Get orders from SQL Server
            var query = _db.LaundryOrders.AsNoTracking();

            // Search by tracking number or customer name
            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                query = query.Where(order =>
                    order.TrackingNumber.Contains(SearchTerm) ||
                    order.CustomerName.Contains(SearchTerm));
            }

            // Filter by laundry status
            if (StatusFilter != "All")
            {
                query = query.Where(order =>
                    order.OrderStatus == StatusFilter);
            }

            // Display oldest orders first
            Orders = await query
                .OrderBy(order => order.CreatedAt)
                .ThenBy(order => order.LaundryOrderId)
                .ToListAsync();
        }
    }
}
