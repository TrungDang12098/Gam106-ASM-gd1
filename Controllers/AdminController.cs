using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AssignmentGD1.Data;
using AssignmentGD1.Models;

namespace AssignmentGD1.Controllers
{
    public class AdminController : Controller
    {
        private readonly MinecraftDbContext _context;

        public AdminController(MinecraftDbContext context)
        {
            _context = context;
        }

        // Action hiển thị danh sách Item
        public async Task<IActionResult> Index()
        {
            // Lấy tất cả Item từ database
            var items = await _context.Items.ToListAsync();
            return View(items); // Trả về giao diện (View) kèm dữ liệu
        }

        // --- CHỨC NĂNG THÊM MỚI ---

        // 1. GET: Mở form để điền thông tin
        public IActionResult Create()
        {
            return View();
        }

        // 2. POST: Nhận dữ liệu và lưu vào SQL
        [HttpPost]
        [ValidateAntiForgeryToken] // Một lớp bảo mật cơ bản của Web
        public async Task<IActionResult> Create(Item newItem)
        {
            // Kiểm tra xem dữ liệu nhập vào có đúng quy định không (ví dụ: có bỏ trống Tên không?)
            if (ModelState.IsValid)
            {
                _context.Items.Add(newItem);        // Thêm vào hàng đợi
                await _context.SaveChangesAsync();  // Lưu thật sự xuống Database
                return RedirectToAction(nameof(Index)); // Lưu xong thì quay về trang danh sách
            }
            // Nếu dữ liệu sai, hiện lại form để nhập lại
            return View(newItem);
        }


    }

}