using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Tour.Model;

namespace Tour.ViewModel
{
    public class QuanLyTourViewModel : BaseViewModel
    {
        // ===== Properties =====
        private ObservableCollection<TourModel> _dsTour;
        public ObservableCollection<TourModel> DsTour
        {
            get => _dsTour;
            set => SetProperty(ref _dsTour, value);
        }

        private TourModel _tourDuocChon;
        public TourModel TourDuocChon
        {
            get => _tourDuocChon;
            set => SetProperty(ref _tourDuocChon, value);
        }

        private string _tuKhomTim = "";
        public string TuKhomTim
        {
            get => _tuKhomTim;
            set { SetProperty(ref _tuKhomTim, value); TimKiem(); }
        }

        private string _loaiTourLoc;
        public string LoaiTourLoc
        {
            get => _loaiTourLoc;
            set { SetProperty(ref _loaiTourLoc, value); TimKiem(); }
        }

        private string _thongBao;
        public string ThongBao
        {
            get => _thongBao;
            set => SetProperty(ref _thongBao, value);
        }

        public int TongSoTour => DsTour?.Count ?? 0;

        public ObservableCollection<string> DsLoaiTour { get; } = new ObservableCollection<string>
        { "Tất cả", "Trong nước", "Nước ngoài" };

        // Danh sách gốc để lọc
        private ObservableCollection<TourModel> _dsTourGoc;

        // ===== Commands =====
        public RelayCommand ThemTourCommand { get; }
        public RelayCommand SuaTourCommand { get; }
        public RelayCommand XoaTourCommand { get; }

        public QuanLyTourViewModel()
        {
            // Khởi tạo giá trị mặc định cho filter
            _loaiTourLoc = "Tất cả";

            LoadDuLieuMau();

            // Command
            ThemTourCommand = new RelayCommand(_ => ThemTour());
            SuaTourCommand = new RelayCommand(_ => SuaTour(), _ => TourDuocChon != null);
            XoaTourCommand = new RelayCommand(_ => XoaTour(), _ => TourDuocChon != null);
        }

        private void LoadDuLieuMau()
        {
            // TODO: Thay bằng truy vấn CSDL thực
            _dsTourGoc = new ObservableCollection<TourModel>
            {
                new TourModel { MaTour=1, TenTour="Tour Đà Lạt 3N2Đ", DiemDen="Đà Lạt", LoaiTour="Trong nước",
                    NgayKhoiHanh=DateTime.Now.AddDays(5), GiaNguoiLon=2500000, GiaTreEm=1500000,
                    SoChoToiDa=30, SoChoDaDat=12, TrangThai="Còn chỗ", SoNgay=3, SoDem=2 },
                new TourModel { MaTour=2, TenTour="Tour Phú Quốc 4N3Đ", DiemDen="Phú Quốc", LoaiTour="Trong nước",
                    NgayKhoiHanh=DateTime.Now.AddDays(10), GiaNguoiLon=4500000, GiaTreEm=2800000,
                    SoChoToiDa=25, SoChoDaDat=25, TrangThai="Hết chỗ", SoNgay=4, SoDem=3 },
                new TourModel { MaTour=3, TenTour="Tour Bangkok Thái Lan 5N4Đ", DiemDen="Bangkok", LoaiTour="Nước ngoài",
                    NgayKhoiHanh=DateTime.Now.AddDays(15), GiaNguoiLon=12000000, GiaTreEm=8000000,
                    SoChoToiDa=20, SoChoDaDat=8, TrangThai="Còn chỗ", SoNgay=5, SoDem=4 },
                new TourModel { MaTour=4, TenTour="Tour Hội An 2N1Đ", DiemDen="Hội An", LoaiTour="Trong nước",
                    NgayKhoiHanh=DateTime.Now.AddDays(-5), GiaNguoiLon=1800000, GiaTreEm=1000000,
                    SoChoToiDa=30, SoChoDaDat=30, TrangThai="Đã kết thúc", SoNgay=2, SoDem=1 },
            };
            DsTour = new ObservableCollection<TourModel>(_dsTourGoc);
            OnPropertyChanged(nameof(TongSoTour));
        }

        private void TimKiem()
        {
            if (_dsTourGoc == null) return;

            var ketQua = _dsTourGoc.AsEnumerable();

            // Lọc theo từ khóa (Tên tour hoặc Điểm đến)
            if (!string.IsNullOrWhiteSpace(TuKhomTim))
            {
                string key = TuKhomTim.ToLower();
                ketQua = ketQua.Where(t =>
                    (t.TenTour != null && t.TenTour.ToLower().Contains(key)) ||
                    (t.DiemDen != null && t.DiemDen.ToLower().Contains(key)));
            }

            // Lọc theo loại tour (Trong nước / Nước ngoài)
            if (LoaiTourLoc != "Tất cả" && !string.IsNullOrEmpty(LoaiTourLoc))
            {
                ketQua = ketQua.Where(t => t.LoaiTour == LoaiTourLoc);
            }

            DsTour = new ObservableCollection<TourModel>(ketQua);

            // Đừng quên thông báo cho giao diện cập nhật lại số lượng tour hiển thị
            OnPropertyChanged(nameof(TongSoTour));
        }

        private void ThemTour()
        {
            // TODO: Mở Dialog nhập thông tin tour mới
            // var dialog = new TourDialog();
            // if (dialog.ShowDialog() == true)
            // {
            //     _dsTourGoc.Add(dialog.Tour);
            //     TimKiem();
            //     ThongBao = $"Đã thêm tour: {dialog.Tour.TenTour}";
            // }
            MessageBox.Show("Mở form thêm tour mới.\nTODO: Tạo TourDialog.xaml", "Thêm Tour");
        }

        private void SuaTour()
        {
            if (TourDuocChon == null) return;
            // TODO: Mở Dialog với dữ liệu tour được chọn
            MessageBox.Show($"Sửa tour: {TourDuocChon.TenTour}\nTODO: Tạo TourDialog.xaml", "Sửa Tour");
        }

        private void XoaTour()
        {
            if (TourDuocChon == null) return;
            var result = MessageBox.Show(
                $"Bạn có chắc muốn xóa tour '{TourDuocChon.TenTour}'?",
                "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                // TODO: Xóa trong CSDL trước
                _dsTourGoc.Remove(TourDuocChon);
                TimKiem();
                ThongBao = "Đã xóa tour thành công.";
            }
        }
    }
}
