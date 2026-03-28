using System;
using System.Collections.ObjectModel;
using System.Windows;
using Tour.Model;

namespace Tour.ViewModel
{
    public class DatTourViewModel : BaseViewModel
    {
        // ===== Tour =====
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
            set { SetProperty(ref _tourDuocChon, value); TinhTien(); OnPropertyChanged(nameof(HienThiThongTinTour)); }
        }

        public Visibility HienThiThongTinTour =>
            TourDuocChon != null ? Visibility.Visible : Visibility.Collapsed;

        // ===== Thông tin khách =====
        private string _tenKhachHang; public string TenKhachHang { get => _tenKhachHang; set => SetProperty(ref _tenKhachHang, value); }
        private string _soDienThoai; public string SoDienThoai { get => _soDienThoai; set => SetProperty(ref _soDienThoai, value); }
        private string _email; public string Email { get => _email; set => SetProperty(ref _email, value); }
        private string _cccd; public string CCCD { get => _cccd; set => SetProperty(ref _cccd, value); }
        private string _diaChi; public string DiaChi { get => _diaChi; set => SetProperty(ref _diaChi, value); }
        private string _ghiChu; public string GhiChu { get => _ghiChu; set => SetProperty(ref _ghiChu, value); }

        private DateTime _ngayDat = DateTime.Today;
        public DateTime NgayDat { get => _ngayDat; set => SetProperty(ref _ngayDat, value); }

        // ===== Số lượng & tiền =====
        private int _soNguoiLon = 1;
        public int SoNguoiLon
        {
            get => _soNguoiLon;
            set { SetProperty(ref _soNguoiLon, value); TinhTien(); }
        }

        private int _soTreEm = 0;
        public int SoTreEm
        {
            get => _soTreEm;
            set { SetProperty(ref _soTreEm, value); TinhTien(); }
        }

        private decimal _tienNguoiLon;
        public decimal TienNguoiLon { get => _tienNguoiLon; set => SetProperty(ref _tienNguoiLon, value); }

        private decimal _tienTreEm;
        public decimal TienTreEm { get => _tienTreEm; set => SetProperty(ref _tienTreEm, value); }

        private decimal _tongTien;
        public decimal TongTien { get => _tongTien; set => SetProperty(ref _tongTien, value); }

        // ===== Thông báo =====
        private string _loiNhapLieu;
        public string LoiNhapLieu { get => _loiNhapLieu; set { SetProperty(ref _loiNhapLieu, value); OnPropertyChanged(nameof(HienThiLoi)); } }
        public Visibility HienThiLoi => !string.IsNullOrEmpty(LoiNhapLieu) ? Visibility.Visible : Visibility.Collapsed;

        private string _thongBaoThanhCong;
        public string ThongBaoThanhCong { get => _thongBaoThanhCong; set { SetProperty(ref _thongBaoThanhCong, value); OnPropertyChanged(nameof(HienThiThanhCong)); } }
        public Visibility HienThiThanhCong => !string.IsNullOrEmpty(ThongBaoThanhCong) ? Visibility.Visible : Visibility.Collapsed;

        // ===== Commands =====
        public RelayCommand XacNhanDatTourCommand { get; }
        public RelayCommand LamMoiFormCommand { get; }

        public DatTourViewModel()
        {
            LoadDsTour();
            XacNhanDatTourCommand = new RelayCommand(_ => XacNhanDatTour());
            LamMoiFormCommand = new RelayCommand(_ => LamMoiForm());
        }

        private void LoadDsTour()
        {
            // TODO: Lấy từ CSDL, chỉ lấy tour "Còn chỗ"
            DsTour = new ObservableCollection<TourModel>
            {
                new TourModel { MaTour=1, TenTour="Tour Đà Lạt 3N2Đ", DiemDen="Đà Lạt",
                    NgayKhoiHanh=DateTime.Now.AddDays(5), GiaNguoiLon=2500000, GiaTreEm=1500000,
                    SoChoToiDa=30, SoChoDaDat=12, TrangThai="Còn chỗ" },
                new TourModel { MaTour=3, TenTour="Tour Bangkok Thái Lan 5N4Đ", DiemDen="Bangkok",
                    NgayKhoiHanh=DateTime.Now.AddDays(15), GiaNguoiLon=12000000, GiaTreEm=8000000,
                    SoChoToiDa=20, SoChoDaDat=8, TrangThai="Còn chỗ" },
            };
        }

        // Tính tiền tự động khi thay đổi tour hoặc số lượng
        private void TinhTien()
        {
            if (TourDuocChon == null) { TongTien = 0; TienNguoiLon = 0; TienTreEm = 0; return; }
            TienNguoiLon = SoNguoiLon * TourDuocChon.GiaNguoiLon;
            TienTreEm = SoTreEm * TourDuocChon.GiaTreEm;
            TongTien = TienNguoiLon + TienTreEm;
        }

        private bool KiemTraHopLe()
        {
            if (TourDuocChon == null) { LoiNhapLieu = "⚠ Vui lòng chọn tour."; return false; }
            if (string.IsNullOrWhiteSpace(TenKhachHang)) { LoiNhapLieu = "⚠ Vui lòng nhập họ tên khách hàng."; return false; }
            if (string.IsNullOrWhiteSpace(SoDienThoai)) { LoiNhapLieu = "⚠ Vui lòng nhập số điện thoại."; return false; }
            if (SoNguoiLon <= 0) { LoiNhapLieu = "⚠ Số người lớn phải lớn hơn 0."; return false; }
            if (SoNguoiLon + SoTreEm > TourDuocChon.SoChoConLai)
            { LoiNhapLieu = $"⚠ Số chỗ còn lại chỉ còn {TourDuocChon.SoChoConLai}."; return false; }
            LoiNhapLieu = "";
            return true;
        }

        private void XacNhanDatTour()
        {
            ThongBaoThanhCong = "";
            if (!KiemTraHopLe()) return;

            // TODO: Lưu vào CSDL
            // var phieu = new DatTourModel { ... };
            // DataProvider.Instance.DB.DatTours.Add(phieu);
            // DataProvider.Instance.DB.SaveChanges();

            ThongBaoThanhCong =
                $"✓ Đặt tour thành công!\n" +
                $"Khách: {TenKhachHang}\n" +
                $"Tour: {TourDuocChon.TenTour}\n" +
                $"Tổng tiền: {TongTien:N0} đ";

            // Cập nhật số chỗ đã đặt (tạm thời trên RAM)
            TourDuocChon.SoChoDaDat += SoNguoiLon + SoTreEm;
        }

        private void LamMoiForm()
        {
            TourDuocChon = null;
            TenKhachHang = "";
            SoDienThoai = "";
            Email = "";
            CCCD = "";
            DiaChi = "";
            GhiChu = "";
            SoNguoiLon = 1;
            SoTreEm = 0;
            NgayDat = DateTime.Today;
            TongTien = 0;
            LoiNhapLieu = "";
            ThongBaoThanhCong = "";
        }
    }
}
