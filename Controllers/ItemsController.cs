using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AssignmentGD1.Data;
using AssignmentGD1.Models;

namespace AssignmentGD1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly MinecraftDbContext _context;

        public ItemsController(MinecraftDbContext context)
        {
            _context = context;
        }

        // Y3.1: Lấy tất cả loại tài nguyên
        [HttpGet("resources")]
        public async Task<IActionResult> GetAllResources()
        {
            // SỬA: x.Type -> x.ItemType
            var list = await _context.Items.Where(x => x.ItemType == "Resource").ToListAsync();
            return Ok(list);
        }

        // Y3.3: Lấy vũ khí có giá trị > 100
        [HttpGet("weapons/expensive")]
        public async Task<IActionResult> GetExpensiveWeapons()
        {
            // SỬA: x.Type -> x.ItemType | x.Price -> x.Value
            var list = await _context.Items
                            .Where(x => x.ItemType == "Weapon" && x.Value > 100)
                            .ToListAsync();
            return Ok(list);
        }

        // Y3.5: Tìm kiếm 'kim cương' và giá < 500
        [HttpGet("search")]
        public async Task<IActionResult> SearchItems()
        {
            // SỬA: x.Name -> x.ItemName | x.Price -> x.Value
            var list = await _context.Items
                            .Where(x => x.ItemName.Contains("kim cương") && x.Value < 500)
                            .ToListAsync();
            return Ok(list);
        }

        // Y3.7: Thêm Item mới
        [HttpPost]
        public async Task<IActionResult> CreateItem([FromBody] Item newItem)
        {
            _context.Items.Add(newItem);
            await _context.SaveChangesAsync();
            return Ok(newItem);
        }

        // Y3.4: Lấy item người chơi CÓ THỂ mua (Đủ tiền)
        [HttpGet("affordable/{accountId}")]
        public async Task<IActionResult> GetAffordableItems(int accountId)
        {
            // SỬA: _context.Accounts
            var acc = await _context.Accounts.FindAsync(accountId);
            if (acc == null) return NotFound("Không tìm thấy tài khoản");

            // SỬA: x.Price -> x.Value | acc.CurrentXP -> acc.EXP
            var list = await _context.Items
                            .Where(x => x.Value <= acc.EXP)
                            .ToListAsync();
            return Ok(list);
        }
    }
}