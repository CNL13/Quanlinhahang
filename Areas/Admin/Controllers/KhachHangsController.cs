using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quanlinhahang.Data;

namespace Quanlinhahang.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class KhachHangsController : Controller
    {
        private readonly QlnhContext _ctx;
        public KhachHangsController(QlnhContext ctx) => _ctx = ctx;

        public async Task<IActionResult> Index()
        {
            var data = await _ctx.KhachHangs.ToListAsync();
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var kh = await _ctx.KhachHangs.FindAsync(id);
            if (kh == null) return NotFound();
            _ctx.KhachHangs.Remove(kh);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
