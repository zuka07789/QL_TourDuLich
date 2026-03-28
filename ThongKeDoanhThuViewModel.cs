using System;
using System.Collections.ObjectModel;
using System.Linq;
using Tour.Model;

namespace Tour.ViewModel
{
    // Model phụ cho thống kê
    public class ThongKeTourModel
    {
        public string TenTour { get; set; }
        public int SoPhieu { get; set; }
        public int TongKhach { get; set; }
        public decimal DoanhThu { get; set; }
        public double PhanTramDoanhThu { get; set; } 
    }

    public class ThongKeDoanhThuViewModel : BaseViewModel
    {
        // ===== KPI Cards =====
        private decimal _tongDoanhThu;
        public decimal TongDoanhThu { get => _tongDoanhThu; set => SetProperty(ref _tongDoanhThu, value); }

        private double _tangTruongDoanhThu;
        public double TangTruongDoanhThu { get => _tangTruongDoanhThu; set => SetProperty(ref _tangTruongDoanhThu, value); }

        private int _tongPhieuDat;
        public int TongPhieuDat { get => _tongPhieuDat; set => SetProperty(ref _tongPhieuDat, value); }

        private string _tourBanChay;
        public string TourBanChay { get => _tourBanChay; set => SetProperty(ref _tourBanChay, value); }

        private int _soPhieuTourBanChay;
        public int SoPhieuTourBanChay { get => _soPhieuTourBanChay; set => SetProperty(ref _soPhieuTourBanChay, value); }

        private int _khachHangMoi;
        public int KhachHangMoi { get => _khachHangMoi; set => SetProperty(ref _khachHangMoi, value); }

        // ===== Bộ lọc =====
        private int _namChon;
        public int NamChon { get => _namChon; set => SetProperty(ref _namChon, value); }

        private string _thangChon;
        public string ThangChon { get => _thangChon; set => SetProperty(ref _thangChon, value); }

        public ObservableCollection<int> DsNam { get; }
        public ObservableCollection<string> DsThang { get; } = new ObservableCollection<string>
        { "Tất cả", "Tháng 1","Tháng 2","Tháng 3","Tháng 4","Tháng 5","Tháng 6",
          "Tháng 7","Tháng 8","Tháng 9","Tháng 10","Tháng 11","Tháng 12" };

        // ===== Bảng thống kê =====
        private ObservableCollection<ThongKeTourModel> _dsThongKeTour;
        public ObservableCollection<ThongKeTourModel> DsThongKeTour
        {
            get => _dsThongKeTour;
            set => SetProperty(ref _dsThongKeTour, value);
        }

        public RelayCommand XemThongKeCommand { get; }

        public ThongKeDoanhThuViewModel()
        {
            int currentYear = DateTime.Now.Year;
            DsNam = new ObservableCollection<int> { currentYear, currentYear - 1, currentYear - 2 };
            NamChon = currentYear;
            ThangChon = "Tất cả";

            XemThongKeCommand = new RelayCommand(_ => LoadThongKe());
            LoadThongKe();
        }

        private void LoadThongKe()
        {
            // TODO: Thay bằng query LINQ/SQL thực từ CSDL
            // GROUP BY TenTour, tính SUM(TongTien), COUNT(MaDatTour)

            var data = new[]
            {
                new ThongKeTourModel { TenTour="Tour Đà Lạt 3N2Đ",      SoPhieu=18, TongKhach=42, DoanhThu=105000000 },
                new ThongKeTourModel { TenTour="Tour Bangkok Thái Lan",   SoPhieu=10, TongKhach=20, DoanhThu=200000000 },
                new ThongKeTourModel { TenTour="Tour Phú Quốc 4N3Đ",     SoPhieu=8,  TongKhach=25, DoanhThu=112500000 },
                new ThongKeTourModel { TenTour="Tour Hội An 2N1Đ",       SoPhieu=5,  TongKhach=12, DoanhThu=21600000  },
            };

            // Tính phần trăm doanh thu (scale về pixel 0-120)
            decimal maxDoanhThu = data.Max(d => d.DoanhThu);
            foreach (var item in data)
                item.PhanTramDoanhThu = maxDoanhThu > 0
                    ? (double)(item.DoanhThu / maxDoanhThu * 120)
                    : 0;

            DsThongKeTour = new ObservableCollection<ThongKeTourModel>(data);

            // Cập nhật KPI
            TongDoanhThu = data.Sum(d => d.DoanhThu);
            TongPhieuDat = data.Sum(d => d.SoPhieu);
            TangTruongDoanhThu = 12.5;  // TODO: tính thực từ kỳ trước
            KhachHangMoi = 15;     // TODO: đếm từ CSDL

            var tourBanChay = data.OrderByDescending(d => d.SoPhieu).First();
            TourBanChay = tourBanChay.TenTour;
            SoPhieuTourBanChay = tourBanChay.SoPhieu;
        }
    }
}
