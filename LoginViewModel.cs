using System.Windows;
using System.Linq;
using Tour.Model;

namespace Tour.ViewModel
{
    public class LoginViewModel : BaseViewModel
    {
        // ===== Properties =====
        private string _tenDangNhap = "";
        public string TenDangNhap
        {
            get => _tenDangNhap;
            set { SetProperty(ref _tenDangNhap, value); XoaLoi(); }
        }

        // PasswordBox không bind được => set từ code-behind
        private string _matKhau = "";
        public string MatKhau
        {
            get => _matKhau;
            set { SetProperty(ref _matKhau, value); XoaLoi(); }
        }

        private bool _ghiNhoTaiKhoan;
        public bool GhiNhoTaiKhoan
        {
            get => _ghiNhoTaiKhoan;
            set => SetProperty(ref _ghiNhoTaiKhoan, value);
        }

        // ===== Trạng thái loading =====
        private bool _dangXuLy = false;
        public bool DangXuLy
        {
            get => _dangXuLy;
            set { SetProperty(ref _dangXuLy, value); OnPropertyChanged(nameof(KhongDangXuLy)); OnPropertyChanged(nameof(HienThiLoading)); }
        }
        public bool KhongDangXuLy => !_dangXuLy;
        public Visibility HienThiLoading => _dangXuLy ? Visibility.Visible : Visibility.Collapsed;

        private string _nhanDangNhap = "Đăng nhập";
        public string NhanDangNhap { get => _nhanDangNhap; set => SetProperty(ref _nhanDangNhap, value); }

        // ===== Thông báo lỗi =====
        private string _loiTenDangNhap = "";
        public string LoiTenDangNhap { get => _loiTenDangNhap; set { SetProperty(ref _loiTenDangNhap, value); OnPropertyChanged(nameof(HienLoiTenDangNhap)); } }
        public Visibility HienLoiTenDangNhap => !string.IsNullOrEmpty(_loiTenDangNhap) ? Visibility.Visible : Visibility.Collapsed;

        private string _loiMatKhau = "";
        public string LoiMatKhau { get => _loiMatKhau; set { SetProperty(ref _loiMatKhau, value); OnPropertyChanged(nameof(HienLoiMatKhau)); } }
        public Visibility HienLoiMatKhau => !string.IsNullOrEmpty(_loiMatKhau) ? Visibility.Visible : Visibility.Collapsed;

        private string _loiDangNhap = "";
        public string LoiDangNhap { get => _loiDangNhap; set { SetProperty(ref _loiDangNhap, value); OnPropertyChanged(nameof(HienLoiDangNhap)); } }
        public Visibility HienLoiDangNhap => !string.IsNullOrEmpty(_loiDangNhap) ? Visibility.Visible : Visibility.Collapsed;

        private bool _tenDangNhapFocused;
        public bool TenDangNhapFocused { get => _tenDangNhapFocused; set => SetProperty(ref _tenDangNhapFocused, value); }

        // ===== Commands =====
        public RelayCommand DangNhapCommand { get; }

        public LoginViewModel()
        {
            DangNhapCommand = new RelayCommand(_ => DangNhap(), _ => KhongDangXuLy);
        }

        private bool KiemTraHopLe()
        {
            bool hopLe = true;

            if (string.IsNullOrWhiteSpace(TenDangNhap))
            {
                LoiTenDangNhap = "Vui lòng nhập tên đăng nhập";
                hopLe = false;
            }
            if (string.IsNullOrWhiteSpace(MatKhau))
            {
                LoiMatKhau = "Vui lòng nhập mật khẩu";
                hopLe = false;
            }
            return hopLe;
        }

        private void DangNhap()
        {
            XoaLoi();
            if (!KiemTraHopLe()) return;

            DangXuLy = true;
            NhanDangNhap = "Đang xác thực...";

            // ================================================================
            // TODO: Thay bằng xác thực CSDL thực
            // Ví dụ với Entity Framework:
            //
            // var nv = DataProvider.Instance.DB.NhanViens
            //     .FirstOrDefault(n => n.TenDangNhap == TenDangNhap
            //                      && n.MatKhau == MatKhau   // nên hash MD5/bcrypt
            //                      && n.TrangThai == true);
            // ================================================================

            // --- Dữ liệu mẫu để test ---
            var dsTaiKhoanMau = new[]
            {
                new { TenDangNhap = "admin",   MatKhau = "123", VaiTro = "QuanLy",   HoTen = "Nguyễn Quản Lý" },
                new { TenDangNhap = "nhanvien",MatKhau = "123", VaiTro = "NhanVien", HoTen = "Trần Nhân Viên" },
            };

            var taiKhoan = dsTaiKhoanMau.FirstOrDefault(
                tk => tk.TenDangNhap == TenDangNhap && tk.MatKhau == MatKhau);

            DangXuLy = false;
            NhanDangNhap = "Đăng nhập";

            if (taiKhoan == null)
            {
                LoiDangNhap = "❌  Tên đăng nhập hoặc mật khẩu không đúng. Vui lòng thử lại.";
                return;
            }

            // Lưu session (có thể dùng static class để truyền giữa các window)
            SessionManager.TenDangNhap = taiKhoan.TenDangNhap;
            SessionManager.HoTen = taiKhoan.HoTen;
            SessionManager.VaiTro = taiKhoan.VaiTro;

            // Điều hướng theo vai trò
            if (taiKhoan.VaiTro == "QuanLy")
            {
                var mainWin = new View.Manage.ManageMainWindow();
                mainWin.Show();
            }
            else
            {
                var mainWin = new View.Staff.StaffMainWindow();
                mainWin.Show();
            }

            // Đóng cửa sổ đăng nhập
            foreach (Window w in Application.Current.Windows)
            {
                if (w is View.Login.LoginView)
                {
                    w.Close();
                    break;
                }
            }
        }

        private void XoaLoi()
        {
            LoiTenDangNhap = "";
            LoiMatKhau = "";
            LoiDangNhap = "";
        }
    }

    
    public static class SessionManager
    {
        public static string TenDangNhap { get; set; }
        public static string HoTen { get; set; }
        public static string VaiTro { get; set; }   // "QuanLy" | "NhanVien"
        public static int MaNV { get; set; }

        public static bool LaQuanLy => VaiTro == "QuanLy";
        public static bool LaNhanVien => VaiTro == "NhanVien";

        public static void XoaSession()
        {
            TenDangNhap = null;
            HoTen = null;
            VaiTro = null;
            MaNV = 0;
        }
    }
}
