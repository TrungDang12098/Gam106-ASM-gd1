using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AssignmentGD1.Data;
using AssignmentGD1.Models;

namespace AssignmentGD1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly MinecraftDbContext _context;

        public TransactionsController(MinecraftDbContext context)
        {
            _context = context;
        }

        // Y3.6: Lấy lịch sử giao dịch của người chơi (Sắp xếp theo thời gian)
        // GET: api/transactions/history/1
        [HttpGet("history/{playerId}")]
        public async Task<IActionResult> GetHistory(int playerId)
        {
            var list = await _context.Transactions // Đảm bảo trong DbContext bạn đặt là "Transactions"
                            .Where(t => t.PlayerID == playerId) // Khớp Model: PlayerID
                            .OrderByDescending(t => t.TransactionDate) // Khớp Model: TransactionDate
                            .Select(t => new
                            {
                                Time = t.TransactionDate,
                                // Nếu mua Item thì lấy tên Item, nếu mua Xe thì lấy tên Xe
                                ProductName = t.PurchasedItemID != null ? t.Item.ItemName : t.Vehicle.VehicleName,
                                Price = t.PricePaid // Khớp Model: PricePaid
                            })
                            .ToListAsync();

            if (list.Count == 0)
            {
                return NotFound("Người chơi này chưa có giao dịch nào.");
            }

            return Ok(list);
        }

        // Y3.9: Lấy danh sách item bán chạy nhất (Top Seller)
        // GET: api/transactions/best-selling-items
        [HttpGet("best-selling-items")]
        public async Task<IActionResult> GetBestSellingItems()
        {
            var list = await _context.Transactions
                            .Where(t => t.PurchasedItemID != null) // Chỉ tính Item, không tính Vehicle
                            .GroupBy(t => t.PurchasedItemID)
                            .Select(g => new
                            {
                                ItemID = g.Key,
                                TotalSold = g.Count() // Đếm số lượng bán ra
                            })
                            .OrderByDescending(x => x.TotalSold) // Sắp xếp giảm dần
                            .ToListAsync();

            return Ok(list);
        }
    }
}