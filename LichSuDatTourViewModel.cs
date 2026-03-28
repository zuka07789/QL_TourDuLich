using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Tour.Model;

namespace Tour.ViewModel
{
    public class LichSuDatTourViewModel : BaseViewModel
    {
        private ObservableCollection<DatTourModel> _dsPhieuDat;
        public ObservableCollection<DatTourModel> DsPhieuDat
        {
            get => _dsPhieuDat;
            set
            {
                _dsPhieuDat = value;
                OnPropertyChanged();
                // Cập nhật các thông số tổng hợp khi danh sách thay đổi
                OnPropertyChanged(nameof(TongPhieu));
                OnPropertyChanged(nameof(TongDoanhThuLoc));
            }
        }

        // Các thuộc tính dùng để lọc dữ liệu
        private string _tuKhomTim = "";
        public string TuKhomTim
        {
            get => _tuKhomTim;
            set { _tuKhomTim = value; OnPropertyChanged(); Loc(); }
        }

        private string _trangThaiLoc = "Tất cả";
        public string TrangThaiLoc
        {
            get => _trangThaiLoc;
            set { _trangThaiLoc = value; OnPropertyChanged(); Loc(); }
        }

        private DateTime? _tuNgay;
        public DateTime? TuNgay
        {
            get => _tuNgay;
            set { _tuNgay = value; OnPropertyChanged(); Loc(); }
        }

        private DateTime? _denNgay;
        public DateTime? DenNgay
        {
            get => _denNgay;
            set { _denNgay = value; OnPropertyChanged(); Loc(); }
        }

        // Thông số thống kê nhanh
        public int TongPhieu => DsPhieuDat?.Count ?? 0;
        public decimal TongDoanhThuLoc => DsPhieuDat?.Sum(p => p.TongTien) ?? 0;

        public ObservableCollection<string> DsTrangThai { get; } = new ObservableCollection<string>
        { "Tất cả", "Chờ xác nhận", "Đã xác nhận", "Đã hủy" };

        private ObservableCollection<DatTourModel> _dsGoc;

        public RelayCommand HuyPhieuCommand { get; }

        public LichSuDatTourViewModel()
        {
            LoadDuLieuMau();

            // Lệnh hủy phiếu: Chỉ cho phép khi trạng thái là "Chờ xác nhận"
            HuyPhieuCommand = new RelayCommand(p => HuyPhieu(p as DatTourModel),
                                                p => (p as DatTourModel)?.TrangThai == "Chờ xác nhận");
        }

        private void LoadDuLieuMau()
        {
            _dsGoc = new ObservableCollection<DatTourModel>
            {
                new DatTourModel { MaDatTour=1, TenKhachHang="Nguyễn Văn A", SoDienThoai="0901111111",
                    TenTour="Tour Đà Lạt 3N2Đ", NgayDat=DateTime.Today.AddDays(-5),
                    TongTien=6500000, TrangThai="Đã xác nhận" },
                new DatTourModel { MaDatTour=2, TenKhachHang="Trần Thị B", SoDienThoai="0912222222",
                    TenTour="Tour Bangkok 5N4Đ", NgayDat=DateTime.Today.AddDays(-2),
                    TongTien=12000000, TrangThai="Chờ xác nhận" },
                new DatTourModel { MaDatTour=3, TenKhachHang="Lê Văn C", SoDienThoai="0923333333",
                    TenTour="Tour Đà Lạt 3N2Đ", NgayDat=DateTime.Today,
                    TongTien=10500000, TrangThai="Chờ xác nhận" }
            };
            DsPhieuDat = new ObservableCollection<DatTourModel>(_dsGoc);
        }

        private void Loc()
        {
            if (_dsGoc == null) return;

            var kq = _dsGoc.AsEnumerable();

            // 1. Lọc theo từ khóa (Tên khách, SĐT, Tên Tour) - Dùng ToLower để tránh lỗi
            if (!string.IsNullOrWhiteSpace(TuKhomTim))
            {
                string key = TuKhomTim.ToLower();
                kq = kq.Where(p =>
                    (p.TenKhachHang != null && p.TenKhachHang.ToLower().Contains(key)) ||
                    (p.SoDienThoai != null && p.SoDienThoai.Contains(key)) ||
                    (p.TenTour != null && p.TenTour.ToLower().Contains(key)));
            }

            // 2. Lọc theo trạng thái
            if (TrangThaiLoc != "Tất cả")
                kq = kq.Where(p => p.TrangThai == TrangThaiLoc);

            // 3. Lọc theo khoảng ngày
            if (TuNgay.HasValue)
                kq = kq.Where(p => p.NgayDat.Date >= TuNgay.Value.Date);

            if (DenNgay.HasValue)
                kq = kq.Where(p => p.NgayDat.Date <= DenNgay.Value.Date);

            DsPhieuDat = new ObservableCollection<DatTourModel>(kq);
        }

        private void HuyPhieu(DatTourModel phieu)
        {
            if (phieu == null) return;

            var result = MessageBox.Show($"Bạn có chắc chắn muốn hủy phiếu đặt của khách: {phieu.TenKhachHang}?",
                "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Thực tế: Gọi Repository để Update DB tại đây
                phieu.TrangThai = "Đã hủy";

                // Refresh lại danh sách hiển thị
                Loc();
                MessageBox.Show("Đã hủy phiếu thành công!");
            }
        }
    }
}