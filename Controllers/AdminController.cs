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

        // --- CHỨC NĂNG XÓA ---
        public async Task<IActionResult> Delete(int id)
        {
            // 1. Tìm vật phẩm theo ID
            var item = await _context.Items.FindAsync(id);

            if (item != null)
            {
                // 2. Xóa khỏi hàng đợi
                _context.Items.Remove(item);
                // 3. Lưu thay đổi vào Database
                await _context.SaveChangesAsync();
            }

            // Xóa xong thì load lại trang danh sách
            return RedirectToAction(nameof(Index));
        }

        // 1. GET: Lấy dữ liệu cũ của Item theo ID và hiển thị ra Form
        public async Task<IActionResult> Edit(int? id)
        {
            // Bước 1: Kiểm tra ID có bị thiếu hay không
            if (id == null)
            {
                return NotFound();
            }

            // Bước 2: Tìm vật phẩm theo ID trong Database
            var item = await _context.Items.FindAsync(id);

            // Bước 3: Nếu không tìm thấy vật phẩm
            if (item == null)
            {
                return NotFound();
            }

            // Bước 4: Trả về View (Form) với dữ liệu cũ của vật phẩm
            return View(item);
        }

        // 2. POST: Nhận dữ liệu mới từ Form và thực hiện cập nhật vào Database
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Item updatedItem)
        {
            // 1. Kiểm tra xem dữ liệu (tên, loại, giá trị) có hợp lệ không
            if (ModelState.IsValid)
            {
                // 2. Báo cho Entity Framework Core biết đối tượng này đã được chỉnh sửa
                _context.Update(updatedItem);

                // 3. Thực hiện lưu thay đổi vào Database
                await _context.SaveChangesAsync();

                // 4. Quay về trang danh sách sau khi lưu thành công
                return RedirectToAction(nameof(Index));
            }

            // Nếu dữ liệu không hợp lệ, trả về form Edit với dữ liệu cũ để sửa lại
            return View(updatedItem);
        }
    }

}