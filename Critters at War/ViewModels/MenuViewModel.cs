using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using Critters_at_War.Resources;
using Critters_at_War.Views;

namespace Critters_at_War.ViewModels
{
    public class MenuViewModel
    {
        private readonly NavigationService _navigationService;
        public ICommand NewMatchCommand { get; }
        public ICommand SettingsCommand { get; }
        public ICommand RulesCommand { get; }
        public ICommand ExitCommand { get; }

        public MenuViewModel(NavigationService navigationService)
        {
            _navigationService = navigationService;
            NewMatchCommand = new RelayCommand(ExecuteNewMatch);
            SettingsCommand = new RelayCommand(ShowSettings);
            RulesCommand = new RelayCommand(ShowRule);
            ExitCommand = new RelayCommand(ExitApp);
        }
        
        private void ExecuteNewMatch(object parameter)
        {
            var gameViewModel = new GameViewModel(_navigationService);
            _navigationService.NavigateTo(new GameView { DataContext = gameViewModel });
        }

        private void ShowSettings(object parameter)
        {
            var settingsViewModel = new SettingsViewModel(_navigationService);
            _navigationService.NavigateTo(new SettingsView { DataContext = settingsViewModel });
        }

        private void ShowRule(object parameter)
        {
            var ruleViewModel = new RuleViewModel(_navigationService);
            _navigationService.NavigateTo(new RuleView { DataContext = ruleViewModel });
        }

        private void ExitApp(object parameter)
        {
            Application.Current.Shutdown();
        }
    }
}
