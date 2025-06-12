using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Critters_at_War.Resources;
using System.Windows;

namespace Critters_at_War.ViewModels
{
    public class RuleViewModel : BaseViewModel
    {
        private readonly NavigationService _navigationService;
        private int _currentPage = 1;
        private const int TotalPages = 6;

        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                if (_currentPage != value && value >= 1 && value <= TotalPages)
                {
                    _currentPage = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CurrentImagePath));
                    OnPropertyChanged(nameof(PreviousButtonVisibility));
                    OnPropertyChanged(nameof(NextButtonVisibility));
                }
            }
        }

        public string CurrentImagePath => $"/Resources/Rules/Page_{CurrentPage}.jpg";
        public Visibility PreviousButtonVisibility => CurrentPage > 1 ? Visibility.Visible : Visibility.Collapsed;
        public Visibility NextButtonVisibility => CurrentPage < TotalPages ? Visibility.Visible : Visibility.Collapsed;

        public ICommand NextPageCommand { get; }
        public ICommand PreviousPageCommand { get; }
        public ICommand BackCommand { get; }

        public RuleViewModel(NavigationService navigationService)
        {
            _navigationService = navigationService;
            NextPageCommand = new RelayCommand(_ => CurrentPage++, _ => CurrentPage < TotalPages);
            PreviousPageCommand = new RelayCommand(_ => CurrentPage--, _ => CurrentPage > 1);
            BackCommand = new RelayCommand(_ => _navigationService.GoBack());
        }
    }
}
