using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tour.Model
{
    public class TourModel
    {
        public int MaTour { get; set; }
        public string TenTour { get; set; }
        public string MoTa { get; set; }
        public string DiemDen { get; set; }
        public string LoaiTour { get; set; }
        public int SoNgay { get; set; }
        public int SoDem { get; set; }
        public decimal GiaNguoiLon { get; set; }
        public decimal GiaTreEm { get; set; }
        public int SoChoToiDa { get; set; }
        public int SoChoDaDat { get; set; }
        public DateTime NgayKhoiHanh { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string TrangThai { get; set; }       // Còn chỗ / Hết chỗ / Đã kết thúc
        public int SoChoConLai => SoChoToiDa - SoChoDaDat;
    }
}
