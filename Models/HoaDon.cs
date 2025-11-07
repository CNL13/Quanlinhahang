using System;
using System.Collections.Generic;

namespace Quanlinhahang.Models;

public partial class HoaDon
{
    public int HoaDonID { get; set; }

    public int DatBanID { get; set; }

    public int? TaiKhoanID { get; set; }

    public DateTime NgayLap { get; set; }

    public decimal TongTien { get; set; }

    public decimal GiamGia { get; set; }

    public int DiemCong { get; set; }

    public int DiemSuDung { get; set; }

    public string? HinhThucThanhToan { get; set; }

    public string TrangThaiThanhToan { get; set; } = null!;

    
public decimal? VAT { get; set; }  // phần trăm VAT, ví dụ 8, 10
public string? LoaiDichVu { get; set; }  // Tại chỗ / Mang về / Giao hàng

public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();

    public virtual DatBan DatBan { get; set; } = null!;

    public virtual TaiKhoan? TaiKhoan { get; set; }
}
