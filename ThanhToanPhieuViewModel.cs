using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Tour.Model;

namespace Tour.ViewModel
{
    public class ThanhToanPhieuViewModel : BaseViewModel
    {
        
        private ObservableCollection<DatTourModel> _dsPhieuDat;
        public ObservableCollection<DatTourModel> DsPhieuDat
        {
            get => _dsPhieuDat;
            set { SetProperty(ref _dsPhieuDat, value); OnPropertyChanged(nameof(SoPhieuChoThanhToan)); }
        }

        private DatTourModel _phieuDuocChon;
        public DatTourModel PhieuDuocChon
        {
            get => _phieuDuocChon;
            set
            {
                SetProperty(ref _phieuDuocChon, value);
                OnPropertyChanged(nameof(ChuaChonPhieu));
                OnPropertyChanged(nameof(DaChonPhieu));
                XoaLoi();
                ResetForm();
            }
        }

        // Visibility helpers
        public Visibility ChuaChonPhieu =>
            PhieuDuocChon == null ? Visibility.Visible : Visibility.Collapsed;
        public Visibility DaChonPhieu =>
            PhieuDuocChon != null ? Visibility.Visible : Visibility.Collapsed;

        public int SoPhieuChoThanhToan =>
            DsPhieuDat?.Count(p => p.TrangThai == "Chờ xác nhận") ?? 0;

        // ===== Tìm kiếm =====
        private string _tuKhomTim = "";
        public string TuKhomTim { get => _tuKhomTim; set => SetProperty(ref _tuKhomTim, value); }

        private string _trangThaiLoc;
        public string TrangThaiLoc { get => _trangThaiLoc; set => SetProperty(ref _trangThaiLoc, value); }

        public ObservableCollection<string> DsTrangThaiLoc { get; } = new ObservableCollection<string>
        { "Tất cả", "Chờ xác nhận", "Đã xác nhận" };

        // ===== Phương thức thanh toán =====
        private bool _laTienMat = true;
        public bool LaTienMat
        {
            get => _laTienMat;
            set { SetProperty(ref _laTienMat, value); if (value) LaChuyenKhoan = false; }
        }

        private bool _laChuyenKhoan = false;
        public bool LaChuyenKhoan
        {
            get => _laChuyenKhoan;
            set { SetProperty(ref _laChuyenKhoan, value); if (value) LaTienMat = false; }
        }

        public string PhuongThucThanhToan => LaTienMat ? "Tiền mặt" : "Chuyển khoản";

        // ===== Tính tiền =====
        private string _soTienKhachDuaStr = "";
        public string SoTienKhachDua
        {
            get => _soTienKhachDuaStr;
            set { SetProperty(ref _soTienKhachDuaStr, value); TinhTienThoi(); }
        }

        private decimal _tienThoi;
        public decimal TienThoi { get => _tienThoi; set => SetProperty(ref _tienThoi, value); }

        private decimal _tienConThieu;
        public decimal TienConThieu { get => _tienConThieu; set => SetProperty(ref _tienConThieu, value); }

        public Visibility HienThiTienThoi =>
            TienThoi > 0 ? Visibility.Visible : Visibility.Collapsed;
        public Visibility HienThiConThieu =>
            TienConThieu > 0 ? Visibility.Visible : Visibility.Collapsed;

        private void TinhTienThoi()
        {
            TienThoi = 0;
            TienConThieu = 0;

            if (PhieuDuocChon == null) return;
            if (!decimal.TryParse(SoTienKhachDua.Replace(",", "").Replace(".", ""),
                out decimal soTienDua)) return;

            decimal tongTien = PhieuDuocChon.TongTien;
            if (soTienDua >= tongTien)
            {
                TienThoi = soTienDua - tongTien;
            }
            else
            {
                TienConThieu = tongTien - soTienDua;
            }

            OnPropertyChanged(nameof(HienThiTienThoi));
            OnPropertyChanged(nameof(HienThiConThieu));
        }

        // ===== Ghi chú =====
        private string _ghiChuThanhToan = "";
        public string GhiChuThanhToan { get => _ghiChuThanhToan; set => SetProperty(ref _ghiChuThanhToan, value); }

        // ===== Thông báo =====
        private string _loiThanhToan = "";
        public string LoiThanhToan { get => _loiThanhToan; set { SetProperty(ref _loiThanhToan, value); OnPropertyChanged(nameof(HienThiLoi)); } }
        public Visibility HienThiLoi => !string.IsNullOrEmpty(LoiThanhToan) ? Visibility.Visible : Visibility.Collapsed;

        private string _thongBaoThanhCong = "";
        public string ThongBaoThanhCong { get => _thongBaoThanhCong; set { SetProperty(ref _thongBaoThanhCong, value); OnPropertyChanged(nameof(HienThiThanhCong)); OnPropertyChanged(nameof(HienNutInBienLai)); } }
        public Visibility HienThiThanhCong => !string.IsNullOrEmpty(ThongBaoThanhCong) ? Visibility.Visible : Visibility.Collapsed;
        public Visibility HienNutInBienLai => !string.IsNullOrEmpty(ThongBaoThanhCong) ? Visibility.Visible : Visibility.Collapsed;

        // ===== Commands =====
        public RelayCommand TimPhieuCommand { get; }
        public RelayCommand XacNhanThanhToanCommand { get; }
        public RelayCommand InBienLaiCommand { get; }

        private ObservableCollection<DatTourModel> _dsGoc;

        public ThanhToanPhieuViewModel()
        {
            TrangThaiLoc = "Chờ xác nhận";
            LoadDuLieuMau();

            TimPhieuCommand = new RelayCommand(_ => TimPhieu());
            XacNhanThanhToanCommand = new RelayCommand(_ => XacNhanThanhToan(),
                                                       _ => PhieuDuocChon != null && PhieuDuocChon.TrangThai == "Chờ xác nhận");
            InBienLaiCommand = new RelayCommand(_ => InBienLai(),
                                                       _ => PhieuDuocChon != null);
        }

        private void LoadDuLieuMau()
        {
            // TODO: Query từ CSDL thực
            _dsGoc = new ObservableCollection<DatTourModel>
            {
                new DatTourModel { MaDatTour=1, TenKhachHang="Nguyễn Văn An",
                    SoDienThoai="0901111111", TenTour="Tour Đà Lạt 3N2Đ",
                    NgayDat=DateTime.Today.AddDays(-3), SoNguoiLon=2, SoTreEm=1,
                    GiaNguoiLon=2500000, GiaTreEm=1500000, TongTien=6500000,
                    TrangThai="Chờ xác nhận" },
                new DatTourModel { MaDatTour=2, TenKhachHang="Trần Thị Bình",
                    SoDienThoai="0912222222", TenTour="Tour Bangkok 5N4Đ",
                    NgayDat=DateTime.Today.AddDays(-1), SoNguoiLon=1, SoTreEm=0,
                    GiaNguoiLon=12000000, GiaTreEm=8000000, TongTien=12000000,
                    TrangThai="Chờ xác nhận" },
                new DatTourModel { MaDatTour=3, TenKhachHang="Lê Minh Cường",
                    SoDienThoai="0923333333", TenTour="Tour Đà Lạt 3N2Đ",
                    NgayDat=DateTime.Today, SoNguoiLon=3, SoTreEm=2,
                    GiaNguoiLon=2500000, GiaTreEm=1500000, TongTien=10500000,
                    TrangThai="Đã xác nhận" },
            };
            // Mặc định hiển thị phiếu Chờ xác nhận
            DsPhieuDat = new ObservableCollection<DatTourModel>(
                _dsGoc.Where(p => p.TrangThai == "Chờ xác nhận"));
        }

        private void TimPhieu()
        {
            var kq = _dsGoc.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(TuKhomTim))
                kq = kq.Where(p =>
                    p.TenKhachHang.IndexOf(TuKhomTim, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    p.SoDienThoai.IndexOf(TuKhomTim, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    p.MaDatTour.ToString() == TuKhomTim);

            if (TrangThaiLoc != "Tất cả" && !string.IsNullOrEmpty(TrangThaiLoc))
                kq = kq.Where(p => p.TrangThai == TrangThaiLoc);

            DsPhieuDat = new ObservableCollection<DatTourModel>(kq);
        }

        private bool KiemTraHopLe()
        {
            if (PhieuDuocChon == null)
            { LoiThanhToan = "Vui lòng chọn phiếu đặt cần thanh toán."; return false; }

            if (string.IsNullOrWhiteSpace(SoTienKhachDua))
            { LoiThanhToan = "⚠ Vui lòng nhập số tiền khách đưa."; return false; }

            if (!decimal.TryParse(SoTienKhachDua.Replace(",", "").Replace(".", ""),
                out decimal soTien) || soTien <= 0)
            { LoiThanhToan = "⚠ Số tiền không hợp lệ."; return false; }

            // Chuyển khoản thì phải đủ tiền
            if (LaChuyenKhoan && soTien < PhieuDuocChon.TongTien)
            { LoiThanhToan = "⚠ Chuyển khoản phải đủ số tiền cần thanh toán."; return false; }

            LoiThanhToan = "";
            return true;
        }

        private void XacNhanThanhToan()
        {
            if (!KiemTraHopLe()) return;

            decimal soTienDua = decimal.Parse(
                SoTienKhachDua.Replace(",", "").Replace(".", ""));

            // TODO: Lưu vào bảng ThanhToan trong CSDL
            // var tt = new ThanhToanModel {
            //     MaDatTour         = PhieuDuocChon.MaDatTour,
            //     SoTienDua         = soTienDua,
            //     PhuongThuc        = PhuongThucThanhToan,
            //     TienThoi          = TienThoi,
            //     NgayThanhToan     = DateTime.Now,
            //     MaNV              = SessionManager.MaNV
            // };
            // DataProvider.Instance.DB.ThanhToans.Add(tt);
            //
            // // Cập nhật trạng thái phiếu
            // var phieu = DataProvider.Instance.DB.DatTours.Find(PhieuDuocChon.MaDatTour);
            // phieu.TrangThai = "Đã xác nhận";
            // DataProvider.Instance.DB.SaveChanges();

            // Cập nhật trên UI
            PhieuDuocChon.TrangThai = "Đã xác nhận";

            ThongBaoThanhCong =
                $"Mã phiếu: #PT{PhieuDuocChon.MaDatTour:D4}\n" +
                $"Khách: {PhieuDuocChon.TenKhachHang}\n" +
                $"Đã thu: {soTienDua:N0} đ  ({PhuongThucThanhToan})\n" +
                (TienThoi > 0 ? $"Thối lại: {TienThoi:N0} đ" : "");

            // Làm mới danh sách
            TimPhieu();
        }

        private void InBienLai()
        {
            if (PhieuDuocChon == null) return;
            // TODO: Mở cửa sổ in biên lai (ReportViewer RDLC)
            // var reportWin = new BienLaiWindow(PhieuDuocChon);
            // reportWin.ShowDialog();
            MessageBox.Show(
                $"In biên lai cho phiếu #{PhieuDuocChon.MaDatTour}\n" +
                $"Khách: {PhieuDuocChon.TenKhachHang}\n" +
                $"Tour: {PhieuDuocChon.TenTour}\n" +
                $"Tổng tiền: {PhieuDuocChon.TongTien:N0} đ\n\n" +
                "TODO: Tích hợp RDLC Report",
                "In biên lai", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void XoaLoi()
        {
            LoiThanhToan = "";
            ThongBaoThanhCong = "";
        }

        private void ResetForm()
        {
            SoTienKhachDua = "";
            GhiChuThanhToan = "";
            LaTienMat = true;
            TienThoi = 0;
            TienConThieu = 0;
            OnPropertyChanged(nameof(HienThiTienThoi));
            OnPropertyChanged(nameof(HienThiConThieu));
        }
    }
}
