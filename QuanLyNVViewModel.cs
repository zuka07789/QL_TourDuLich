using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Tour.Model;

namespace Tour.ViewModel
{
    public class QuanLyNVViewModel : BaseViewModel
    {
        private ObservableCollection<NhanVienModel> _dsNhanVien;
        public ObservableCollection<NhanVienModel> DsNhanVien
        {
            get => _dsNhanVien;
            set => SetProperty(ref _dsNhanVien, value);
        }

        private NhanVienModel _nvDuocChon;
        public NhanVienModel NVDuocChon
        {
            get => _nvDuocChon;
            set => SetProperty(ref _nvDuocChon, value);
        }

        private string _tuKhomTim = "";
        public string TuKhomTim
        {
            get => _tuKhomTim;
            set { SetProperty(ref _tuKhomTim, value); TimKiem(); }
        }

        private string _thongBao;
        public string ThongBao
        {
            get => _thongBao;
            set => SetProperty(ref _thongBao, value);
        }

        public ObservableCollection<string> DsGioiTinh { get; } =
            new ObservableCollection<string> { "Nam", "Nữ", "Khác" };

        public ObservableCollection<string> DsVaiTro { get; } =
            new ObservableCollection<string> { "QuanLy", "NhanVien" };

        private ObservableCollection<NhanVienModel> _dsNVGoc;

        public RelayCommand ThemNVCommand { get; }
        public RelayCommand XoaNVCommand { get; }
        public RelayCommand LuuNVCommand { get; }
        public RelayCommand LamMoiCommand { get; }

        public QuanLyNVViewModel()
        {
            LoadDuLieuMau();
            ThemNVCommand = new RelayCommand(_ => ThemNV());
            XoaNVCommand = new RelayCommand(_ => XoaNV(), _ => NVDuocChon != null);
            LuuNVCommand = new RelayCommand(_ => LuuNV(), _ => NVDuocChon != null);
            LamMoiCommand = new RelayCommand(_ => LoadDuLieuMau());
        }

        private void LoadDuLieuMau()
        {
            // TODO: Thay bằng query CSDL
            _dsNVGoc = new ObservableCollection<NhanVienModel>
            {
                new NhanVienModel { MaNV=1, HoTen="Nguyễn Văn An", GioiTinh="Nam",
                    NgaySinh=new DateTime(1990,5,15), SoDienThoai="0901234567",
                    Email="an.nv@tour.vn", ChucVu="Trưởng phòng", VaiTro="QuanLy",
                    TenDangNhap="admin", TrangThai=true, NgayVaoLam=new DateTime(2020,1,1) },
                new NhanVienModel { MaNV=2, HoTen="Trần Thị Bình", GioiTinh="Nữ",
                    NgaySinh=new DateTime(1995,8,20), SoDienThoai="0912345678",
                    Email="binh.tt@tour.vn", ChucVu="Nhân viên kinh doanh", VaiTro="NhanVien",
                    TenDangNhap="binh.tt", TrangThai=true, NgayVaoLam=new DateTime(2021,3,15) },
                new NhanVienModel { MaNV=3, HoTen="Lê Minh Cường", GioiTinh="Nam",
                    NgaySinh=new DateTime(1993,2,10), SoDienThoai="0923456789",
                    Email="cuong.lm@tour.vn", ChucVu="Hướng dẫn viên", VaiTro="NhanVien",
                    TenDangNhap="cuong.lm", TrangThai=false, NgayVaoLam=new DateTime(2019,6,1) },
            };
            DsNhanVien = new ObservableCollection<NhanVienModel>(_dsNVGoc);
        }

        private void TimKiem()
        {
            if (_dsNVGoc == null) return;

            if (string.IsNullOrWhiteSpace(TuKhomTim))
            {
                DsNhanVien = new ObservableCollection<NhanVienModel>(_dsNVGoc);
                return;
            }

            // Chuyển từ khóa về chữ thường để so sánh an toàn
            string key = TuKhomTim.ToLower();

            var kq = _dsNVGoc.Where(nv =>
                (nv.HoTen != null && nv.HoTen.ToLower().Contains(key)) ||
                (nv.SoDienThoai != null && nv.SoDienThoai.Contains(key)) ||
                (nv.ChucVu != null && nv.ChucVu.ToLower().Contains(key))
            );

            DsNhanVien = new ObservableCollection<NhanVienModel>(kq);
        }

        private void ThemNV()
        {
            // Tính mã nhân viên mới
            int maMoi = _dsNVGoc.Count > 0 ? _dsNVGoc.Max(n => n.MaNV) + 1 : 1;

            var nvMoi = new NhanVienModel
            {
                MaNV = maMoi,
                HoTen = "Nhân viên mới " + maMoi,
                GioiTinh = "Nam",
                NgaySinh = DateTime.Now.AddYears(-20), // Mặc định 20 tuổi
                TrangThai = true,
                VaiTro = "NhanVien",
                NgayVaoLam = DateTime.Now
            };

            _dsNVGoc.Add(nvMoi);

            // Cập nhật lại danh sách hiển thị
            TimKiem();

            // Tự động chọn nhân viên mới tạo để người dùng sửa thông tin ngay
            NVDuocChon = nvMoi;

            ThongBao = "Đã tạo nhân viên mới. Hãy điền đầy đủ thông tin và nhấn Lưu.";
        }

        private void XoaNV()
        {
            if (NVDuocChon == null) return;
            var r = MessageBox.Show($"Xóa nhân viên '{NVDuocChon.HoTen}'?",
                "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (r == MessageBoxResult.Yes)
            {
                _dsNVGoc.Remove(NVDuocChon);
                TimKiem();
                ThongBao = "Đã xóa nhân viên.";
            }
        }

        private void LuuNV()
        {
            if (NVDuocChon == null) return;
            // TODO: Cập nhật vào CSDL
            ThongBao = $"✓ Đã lưu thông tin: {NVDuocChon.HoTen}";
        }
    }
}
