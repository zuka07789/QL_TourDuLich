using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Tour.View.Staff;

namespace Tour.View.Manage
{
    public partial class ManageMainWindow : Window
    {
        private DispatcherTimer _clock;

        public ManageMainWindow()
        {
            InitializeComponent();
            StartClock();
            LoadUserControl("Dashboard");
        }

        // Khởi động đồng hồ hiển thị giờ
        private void StartClock()
        {
            _clock = new DispatcherTimer();
            _clock.Interval = TimeSpan.FromSeconds(1);
            _clock.Tick += (s, e) =>
            {
                txtClock.Text = DateTime.Now.ToString("HH:mm  |  dd/MM/yyyy");
            };
            _clock.Start();
            txtClock.Text = DateTime.Now.ToString("HH:mm  |  dd/MM/yyyy");
        }

        // Xử lý sự kiện click menu điều hướng
        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && rb.Tag is string tag)
            {
                LoadUserControl(tag);
            }
        }

        // Load UserControl tương ứng vào vùng nội dung
        private void LoadUserControl(string tag)
        {
            UserControl uc = null;

            switch (tag)
            {
                case "Dashboard":
                    // UC_Dashboard hiển thị thống kê nhanh: tổng tour, doanh thu tháng, đặt chờ xử lý
                    // uc = new UC_Dashboard();
                    txtPageTitle.Text = "Dashboard";
                    txtPageSubtitle.Text = "Tổng quan hệ thống quản lý tour";
                    break;

                case "QuanLyTour":
                    // UC_QuanLyTour: thêm/sửa/xóa tour, tìm kiếm, lọc theo loại tour/trạng thái
                    uc = new UC_QuanLyTour();
                    txtPageTitle.Text = "Quản lý Tour";
                    txtPageSubtitle.Text = "Thêm, sửa, xóa và tìm kiếm thông tin tour";
                    break;

                case "QuanLyNV":
                    // UC_QuanLyNV: quản lý nhân viên, phân ca, thông tin liên hệ
                    uc = new UC_QuanLyNV();
                    txtPageTitle.Text = "Quản lý Nhân viên";
                    txtPageSubtitle.Text = "Danh sách và thông tin nhân viên";
                    break;

                case "QuanLyKhachHang":
                    // UC_QuanLyKhachHang: danh sách khách hàng, lịch sử đặt tour
                    // uc = new UC_QuanLyKhachHang();
                    txtPageTitle.Text = "Quản lý Khách hàng";
                    txtPageSubtitle.Text = "Danh sách và thông tin khách hàng";
                    break;

                case "DatTour":
                    // UC_DatTour: tạo phiếu đặt tour mới cho khách
                    uc = new UC_DatTour(); // dùng chung với Staff
                    txtPageTitle.Text = "Đặt Tour";
                    txtPageSubtitle.Text = "Tạo phiếu đặt tour cho khách hàng";
                    break;

                case "LichSuDatTour":
                    // UC_LichSuDatTour: xem toàn bộ lịch sử, lọc theo thời gian/trạng thái
                    uc = new UC_LichSuDatTour();
                    txtPageTitle.Text = "Lịch sử Đặt Tour";
                    txtPageSubtitle.Text = "Tra cứu và quản lý các phiếu đặt tour";
                    break;

                case "ThongKeDoanhThu":
                    // UC_ThongKeDoanhThu: biểu đồ doanh thu theo tháng, top tour, so sánh kỳ
                    uc = new UC_ThongKeDoanhThu();
                    txtPageTitle.Text = "Thống kê Doanh thu";
                    txtPageSubtitle.Text = "Biểu đồ và báo cáo doanh thu";
                    break;

                case "BaoCaoTour":
                    // UC_BaoCaoTour: in báo cáo tour (Report/RDLC), xuất Excel/PDF
                    // uc = new UC_BaoCaoTour();
                    txtPageTitle.Text = "Báo cáo Tour";
                    txtPageSubtitle.Text = "In ấn và xuất báo cáo tour";
                    break;

                case "PhanQuyen":
                    // UC_PhanQuyen: tạo tài khoản, gán quyền Quản lý / Nhân viên
                    // uc = new UC_PhanQuyen();
                    txtPageTitle.Text = "Phân quyền";
                    txtPageSubtitle.Text = "Quản lý tài khoản và quyền truy cập";
                    break;
            }

            MainContentArea.Content = uc;
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc muốn đăng xuất?",
                "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                // Quay về màn hình đăng nhập
                // new LoginWindow().Show();
                this.Close();
            }
        }
    }
}
