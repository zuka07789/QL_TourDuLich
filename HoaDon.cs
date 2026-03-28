using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tour.Model
{
    public class HoaDon
    {
        public string TenTour { get; set; }
        public int SoLuong { get; set; }
        public double Gia { get; set; }
        public double ThanhTien => SoLuong * Gia;
    }
}
