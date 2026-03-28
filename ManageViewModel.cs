using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using Tour.View.Manage;

namespace Tour.ViewModel
{
    internal class ManageViewModel:BaseViewModel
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
        public RelayCommand NavigateBaoCaoTour { get; set; }
        public RelayCommand NavigateLichSuDatTour { get; set; }
        public RelayCommand NavigatePhanQuyen { get; set; }
        public RelayCommand NavigateQuanLyKhachHang { get; set; }
        public RelayCommand NavigateQuanLyNV { get; set; }
        public RelayCommand NavigateThongKeDoanhThu { get; set; }
        public RelayCommand NavigateQuanLyTour { get; set; }


        public ManageViewModel()
        {
            NavigateDatTour = new RelayCommand(o =>
            {
                CurrentView = new UC_DatTour();
            });


         


            NavigateLichSuDatTour = new RelayCommand(o =>
            {
                CurrentView = new UC_LichSuDatTour();
            });


            
        }

    }
}
