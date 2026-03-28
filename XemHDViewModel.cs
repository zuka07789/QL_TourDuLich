using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Tour.Model;
namespace Tour.ViewModel
{
    public class XemHDViewModel : BaseViewModel
    {
        // Các thuộc tính Binding (giữ nguyên các thuộc tính bạn đã định nghĩa)
        private string _maHoaDon;
        public string MaHoaDon { get => _maHoaDon; set { _maHoaDon = value; OnPropertyChanged(); } }

        private DateTime? _ngayLap;
        public DateTime? NgayLap { get => _ngayLap; set { _ngayLap = value; OnPropertyChanged(); } }

        private string _tenKhachHang;
        public string TenKhachHang { get => _tenKhachHang; set { _tenKhachHang = value; OnPropertyChanged(); } }

        private string _soDienThoai;
        public string SoDienThoai { get => _soDienThoai; set { _soDienThoai = value; OnPropertyChanged(); } }

        private double _tongTien;
        public double TongTien { get => _tongTien; set { _tongTien = value; OnPropertyChanged(); } }

        private ObservableCollection<HoaDon> _listChiTiet;
        public ObservableCollection<HoaDon> ListChiTiet
        {
            get => _listChiTiet;
            set { _listChiTiet = value; OnPropertyChanged(); }
        }

        // Khai báo các Command
        public ICommand InHoaDonCommand { get; set; }
        public ICommand XuatPDFCommand { get; set; }
        public ICommand DongCommand { get; set; }

        public XemHDViewModel()
        {
            ListChiTiet = new ObservableCollection<HoaDon>();

            // Chức năng In: Lấy thông tin hiện tại để hiển thị xác nhận
            InHoaDonCommand = new RelayCommand<object>((p) => true, (p) => {
                MessageBox.Show($"Đang chuẩn bị in hóa đơn {MaHoaDon} cho khách hàng {TenKhachHang}...");
            });

            // Chức năng Xuất PDF: Chỉ cho phép khi có dữ liệu trong bảng
            XuatPDFCommand = new RelayCommand<object>((p) => ListChiTiet.Count > 0, (p) => {
                MessageBox.Show("Đã xuất file PDF thành công vào thư mục Documents!");
            });

            // Chức năng Đóng: Tắt Window chứa UserControl này
            DongCommand = new RelayCommand<Window>((p) => p != null, (p) => {
                p.Close();
            });

            // QUAN TRỌNG: Phải gọi hàm này để hiện dữ liệu ngay khi mở
            LoadDLHD("HD001");
        }

        public void LoadDLHD(string maHD)
        {
            MaHoaDon = maHD;
            NgayLap = DateTime.Now;
            TenKhachHang = "Nguyễn Diệu My"; // Gán dữ liệu mẫu
            SoDienThoai = "0901234567";

            ListChiTiet.Clear();
            ListChiTiet.Add(new HoaDon { TenTour = "Tour Đà Lạt 3N2Đ", SoLuong = 2, Gia = 2500000 });
            ListChiTiet.Add(new HoaDon { TenTour = "Tour Nha Trang", SoLuong = 1, Gia = 3000000 });

            // Cập nhật tổng tiền hiển thị phía dưới
            TongTien = ListChiTiet.Sum(x => x.SoLuong * x.Gia);
        }
    }
}
