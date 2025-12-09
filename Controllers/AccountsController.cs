using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AssignmentGD1.Data;
using AssignmentGD1.Models;

namespace AssignmentGD1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly MinecraftDbContext _context;

        public AccountsController(MinecraftDbContext context)
        {
            _context = context;
        }

        // Y3.2: Lấy thông tin người chơi theo chế độ chơi
        [HttpGet("by-mode/{modeName}")]
        public async Task<IActionResult> GetPlayersByMode(string modeName)
        {
            // Join bảng Account với GameMode để lọc theo tên chế độ
            var list = await _context.Accounts
                            .Include(a => a.GameMode)
                            .Where(a => a.GameMode.ModeName == modeName)
                            .ToListAsync();
            return Ok(list);
        }

        // Y3.8: Cập nhật mật khẩu của người chơi
        [HttpPut("update-password/{playerId}")]
        public async Task<IActionResult> UpdatePassword(int playerId, [FromBody] string newPass)
        {
            // Sử dụng PlayerID đúng như trong Model của bạn
            var acc = await _context.Accounts.FindAsync(playerId);
            if (acc == null) return NotFound("Không tìm thấy người chơi");

            // Sử dụng PasswordHash đúng như trong Model của bạn
            acc.PasswordHash = newPass;

            await _context.SaveChangesAsync();
            return Ok("Cập nhật mật khẩu thành công");
        }

        // Y3.10: Lấy danh sách người chơi và số lần họ đã mua hàng
        [HttpGet("stats")]
        public async Task<IActionResult> GetPlayerStats()
        {
            var data = await _context.Accounts
                        .Select(a => new {
                            Name = a.Username, // Sử dụng Username
                            PurchaseCount = a.Transactions.Count() // Đếm số lượng trong TransactionHistory
                        })
                        .ToListAsync();
            return Ok(data);
        }
    }
}