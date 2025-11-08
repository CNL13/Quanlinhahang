using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quanlinhahang.Data;
using Quanlinhahang.Models;

namespace Quanlinhahang.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class KhachHangsController : Controller
    {
        private readonly QlnhContext _ctx;
        public KhachHangsController(QlnhContext ctx) => _ctx = ctx;

        // LẤY HẠNG: chỉ cần Include navigation
        public async Task<IActionResult> Index()
        {
            var data = await _ctx.KhachHangs
                                 .Include(k => k.HangThanhVien)
                                 .AsNoTracking()
                                 .ToListAsync();
            return View(data);
        }

        // XÓA CỨNG trong DB
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var kh = await _ctx.KhachHangs.FindAsync(id);
            if (kh == null) return NotFound();

            // Nếu FK DatBan->KhachHang đã ON DELETE SET NULL thì không cần đoạn dưới.
            // _ctx.Entry(kh).Collection<DatBan>("DatBans").Load(); // nếu cần

            _ctx.KhachHangs.Remove(kh);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
