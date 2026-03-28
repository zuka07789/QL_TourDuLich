using System.Windows;
using System.Windows.Controls;
using Tour.ViewModel;
using Tour.View.Manage;
using Tour.View.Staff;

namespace Tour.View.Login
{
    public partial class LoginView : Window
    {
        private bool _showingPassword = false;

        public LoginView()
        {
            InitializeComponent();
        }

       
        private void txtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.MatKhau = txtPassword.Password;
        }

       
        private void btnShowPass_Click(object sender, RoutedEventArgs e)
        {
            _showingPassword = !_showingPassword;
            if (_showingPassword)
            {
               
                txtPassword.Visibility = Visibility.Collapsed;
                             btnShowPass.Content = "🙈";
            }
            else
            {
                txtPassword.Visibility = Visibility.Visible;
                btnShowPass.Content = "👁";
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

    
        protected override void OnMouseLeftButtonDown(System.Windows.Input.MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }
    }
}
