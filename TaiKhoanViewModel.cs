using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Tour.Model;

namespace Tour.ViewModel
{
    public class TaiKhoanViewModel : BaseViewModel
    {
        public ObservableCollection<TaiKhoanModel> DanhSachTaiKhoan { get; set; }

        private TaiKhoanModel _selectedTaiKhoan;
        public TaiKhoanModel SelectedTaiKhoan
        {
            get => _selectedTaiKhoan;
            set
            {
                _selectedTaiKhoan = value;
                OnPropertyChanged();

                if (value != null)
                {
                    MaTK = value.MaTK;
                    Username = value.Username;
                    Password = value.Password;
                    Role = value.Role;
                    TrangThai = value.TrangThai;
                }
            }
        }

        // Properties cho Form nhập liệu
        private string _maTK;
        public string MaTK { get => _maTK; set { _maTK = value; OnPropertyChanged(); } }

        private string _username;
        public string Username { get => _username; set { _username = value; OnPropertyChanged(); } }

        private string _password;
        public string Password { get => _password; set { _password = value; OnPropertyChanged(); } }

        private string _role;
        public string Role { get => _role; set { _role = value; OnPropertyChanged(); } }

        private string _trangThai;
        public string TrangThai { get => _trangThai; set { _trangThai = value; OnPropertyChanged(); } }

        public ICommand AddCommand { get; set; }
        public ICommand UpdateCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand ClearCommand { get; set; }

        public TaiKhoanViewModel()
        {
            DanhSachTaiKhoan = new ObservableCollection<TaiKhoanModel>();

            // Dữ liệu mẫu ban đầu
            DanhSachTaiKhoan.Add(new TaiKhoanModel { MaTK = "TK01", Username = "admin", Role = "Admin", TrangThai = "Hoạt động" });
            DanhSachTaiKhoan.Add(new TaiKhoanModel { MaTK = "TK02", Username = "nhanvien1", Role = "Nhân viên", TrangThai = "Hoạt động" });

            // THÊM MỚI
            AddCommand = new RelayCommand(o =>
            {
                var tk = new TaiKhoanModel
                {
                    MaTK = MaTK,
                    Username = Username,
                    Password = Password,
                    Role = Role, // Bây giờ Role đã là String nhờ sửa XAML
                    TrangThai = TrangThai
                };
                DanhSachTaiKhoan.Add(tk);
                Clear();
            });

            // CẬP NHẬT
            UpdateCommand = new RelayCommand(o =>
            {
                if (SelectedTaiKhoan != null)
                {
                    // 1. Lưu vị trí dòng đang chọn
                    int index = DanhSachTaiKhoan.IndexOf(SelectedTaiKhoan);

                    // 2. Cập nhật dữ liệu mới từ Form vào đối tượng
                    SelectedTaiKhoan.MaTK = MaTK;
                    SelectedTaiKhoan.Username = Username;
                    SelectedTaiKhoan.Role = Role;
                    SelectedTaiKhoan.TrangThai = TrangThai;

                    // 3. MẸO: Gán đè chính nó vào danh sách để kích hoạt giao diện cập nhật
                    DanhSachTaiKhoan[index] = SelectedTaiKhoan;

                    Clear();
                }
            });

            // XÓA
            DeleteCommand = new RelayCommand(o =>
            {
                if (SelectedTaiKhoan != null)
                {
                    DanhSachTaiKhoan.Remove(SelectedTaiKhoan);
                    Clear();
                }
            });

            ClearCommand = new RelayCommand(o => Clear());
        }

        void Clear()
        {
            MaTK = "";
            Username = "";
            Password = "";
            Role = null; // Reset ComboBox
            TrangThai = null;
            SelectedTaiKhoan = null;
        }
    }

}
