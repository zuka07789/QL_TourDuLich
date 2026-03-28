using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using Tour.View.Staff;


namespace Tour.ViewModel
{
    internal class StaffViewModel : BaseViewModel
    {
        UserControl _currentView;
        public UserControl CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged(nameof(CurrentView));
            }
        }
        public RelayCommand NavigateDatTour { get; set; }
        public RelayCommand NavigateLichSuDatTour { get; set; }
        public RelayCommand NavigateThanhToanPhieu { get; set; }
        public RelayCommand NavigateTaiKhoan { get; set; }
        public RelayCommand NavigateTimKiemTour { get; set; }
       


        public StaffViewModel()
        {
            NavigateDatTour = new RelayCommand(o =>
            {
                CurrentView = new UC_DatTour();
            });


            NavigateLichSuDatTour = new RelayCommand(o =>
            {
                CurrentView = new UC_LichSuDatTour();
            });


            NavigateThanhToanPhieu = new RelayCommand(o =>
            {
                CurrentView = new UC_ThanhToanPhieu();
            });
            NavigateTaiKhoan = new RelayCommand(o =>
            {
                CurrentView = new UC_TaiKhoan();
            });


        }

    }
}
