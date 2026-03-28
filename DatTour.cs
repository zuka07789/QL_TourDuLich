using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tour.Model
{
    public class DatTourModel
    {
        public int MaDatTour { get; set; }
        public int MaKH { get; set; }
        public string TenKhachHang { get; set; }
        public string SoDienThoai { get; set; }
        public int MaTour { get; set; }
        public string TenTour { get; set; }
        public DateTime NgayDat { get; set; }
        public int SoNguoiLon { get; set; }
        public int SoTreEm { get; set; }
        public decimal GiaNguoiLon { get; set; }
        public decimal GiaTreEm { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; }
        public string GhiChu { get; set; }
        public int MaNV { get; set; }
        public string TenNhanVien { get; set; }
    }
}
