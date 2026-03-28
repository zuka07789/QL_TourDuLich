using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Tour.View.Staff;

namespace Tour.View.Staff
{
    public partial class StaffMainWindow : Window
    {
        private DispatcherTimer _clock;

        public StaffMainWindow()
        {
            InitializeComponent();
            StartClock();
            LoadUserControl("UC_DatTour.xaml");
        }

        private void StartClock()
        {
            _clock = new DispatcherTimer();
            _clock.Interval = TimeSpan.FromSeconds(1);
            _clock.Tick += (s, e) =>
                txtClock.Text = DateTime.Now.ToString("HH:mm  |  dd/MM/yyyy");
            _clock.Start();
            txtClock.Text = DateTime.Now.ToString("HH:mm  |  dd/MM/yyyy");
        }

        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && rb.Tag is string tag)
                LoadUserControl(tag);
        }

        private void LoadUserControl(string tag)
        {
            UserControl uc = null;

            switch (tag)
            {
                case "DatTour":
                    
                    uc = new UC_DatTour();
                    txtPageTitle.Text = "Đặt Tour";
                    txtPageSubtitle.Text = "Tạo phiếu đặt tour mới cho khách hàng";
                    break;

                case "LichSuDatTour":
                    // UC_LichSuDatTour: danh sách phiếu đặt, lọc theo trạng thái, tìm theo tên khách/tour
                    uc = new UC_LichSuDatTour();
                    txtPageTitle.Text = "Lịch sử Đặt Tour";
                    txtPageSubtitle.Text = "Tra cứu các phiếu đặt tour đã tạo";
                    break;

                case "TimKiemTour":
                    // UC_TimKiemTour: tìm kiếm tour theo tên, ngày khởi hành, loại tour, giá
                    // uc = new UC_TimKiemTour();
                    txtPageTitle.Text = "Tìm kiếm Tour";
                    txtPageSubtitle.Text = "Tìm kiếm và xem chi tiết các tour";
                    break;

                case "ThongTinKhachHang":
                    // UC_ThongTinKhachHang (chỉ xem, không sửa xóa - giới hạn quyền nhân viên)
                    // uc = new UC_ThongTinKhachHang();
                    txtPageTitle.Text = "Thông tin Khách hàng";
                    txtPageSubtitle.Text = "Tra cứu thông tin khách hàng";
                    break;

                case "HoSoCaNhan":
                    // UC_HoSoCaNhan: xem và cập nhật thông tin cá nhân nhân viên
                    // uc = new UC_HoSoCaNhan();
                    txtPageTitle.Text = "Hồ sơ cá nhân";
                    txtPageSubtitle.Text = "Thông tin tài khoản của bạn";
                    break;

                case "DoiMatKhau":
                    // UC_DoiMatKhau: đổi mật khẩu đăng nhập
                    // uc = new UC_DoiMatKhau();
                    txtPageTitle.Text = "Đổi mật khẩu";
                    txtPageSubtitle.Text = "Cập nhật mật khẩu đăng nhập";
                    break;
            }

            MainContentArea.Content = uc;
        }

        
        private void btnDatTourNhanh_Click(object sender, RoutedEventArgs e)
        {
            btnDatTour.IsChecked = true;
            LoadUserControl("DatTour");
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc muốn đăng xuất?",
                "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
               
                this.Close();
            }
        }


    }
}
