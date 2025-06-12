using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Critters_at_War.Resources;

namespace Critters_at_War.ViewModels
{
    public class CardInfo
    {
        public string ImagePath { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
    public class SettingsViewModel : BaseViewModel
    {
        private readonly NavigationService _navigationService;
        private bool _isFullScreen;
        
        public bool IsFullScreen
        {
            get => _isFullScreen;
            set
            {
                if (_isFullScreen != value)
                {
                    _isFullScreen = value;
                    OnPropertyChanged();
                    ApplyFullScreenSetting();
                }
            }
        }

        private ObservableCollection<CardInfo> _cards;
        public ObservableCollection<CardInfo> Cards
        {
            get => _cards;
            set
            {
                _cards = value;
                OnPropertyChanged();
            }
        }

        private bool _isCardsListVisible = false;
        public bool IsCardsListVisible
        {
            get => _isCardsListVisible;
            set
            {
                _isCardsListVisible = value;
                OnPropertyChanged();
            }
        }

        public ICommand BackCommand { get; }
        public ICommand ShowCardsCommand { get; }
        public ICommand CloseCardsCommand { get; }

        public SettingsViewModel(NavigationService navigationService)
        {
            _navigationService = navigationService;
            BackCommand = new RelayCommand(_ => _navigationService.GoBack());
            ShowCardsCommand = new RelayCommand(_ => ToggleCardsList());
            CloseCardsCommand = new RelayCommand(_ => ToggleCardsList());
            InitializeCards();
        }

        private void ApplyFullScreenSetting()
        {
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow != null)
            {
                if (IsFullScreen)
                {
                    mainWindow.WindowStyle = WindowStyle.None;
                    mainWindow.WindowState = WindowState.Maximized;
                }
                else
                {
                    mainWindow.WindowStyle = WindowStyle.SingleBorderWindow;
                    mainWindow.WindowState = WindowState.Normal;
                }
            }
        }
        private void InitializeCards()
    {
        Cards = new ObservableCollection<CardInfo>
        {
            new CardInfo 
            { 
                ImagePath = "/Resources/Cards/Reinforce_L1.jpg", 
                Name = "Підкріплення", 
                Description = "Візьміть 1 карту і розіграйте її долілиць у суміжний театр" 
            },
            new CardInfo 
            { 
                ImagePath = "/Resources/Cards/Ambush_L2.jpg", 
                Name = "Засідка", 
                Description = "Переверніть будь-яку ненакриту картку"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Maneuver_L3.jpg",
                Name = "Маневр",
                Description = "Переверніть одну ненакриту картку в суміжному театрі"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Cover_Fire_L4.jpg",
                Name = "Прикриття",
                Description = "Усі картки, накриті цією карткою, отримують силу 4"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Disrupt_L5.jpg",
                Name = "Підрив",
                Description = "Починаючи з вас, кожен гравець обирає та перевертає одну зі своїх ненакритих карток"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Heavy_Tanks_L6.jpg",
                Name = "Важкі танки",
                Description = "Просто сильна карта"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Support_A1.jpg",
                Name = "Підтримка",
                Description = "Ви отримуєте +3 сили у кожному суміжному театрі"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Air_Drop_A2.jpg",
                Name = "Повітряний десант",
                Description = "Наступного разу, коли ви розігруєте картку, ви можете зіграти її у невідповідний театр"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Maneuver_A3.jpg",
                Name = "Маневр",
                Description = "Переверніть одну ненакриту картку в суміжному театрі"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Aerodrome_A4.jpg",
                Name = "Аеродром",
                Description = "Ви можете розігрувати картки силою 3 або менше у театри, що не відповідають їх типу"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Containment_A5.jpg",
                Name = "Стримування",
                Description = "Якщо будь який гравець розігрує карту долілиць, ця карта знищується"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Heavy_Bombers_A6.jpg",
                Name = "Важкі бомбардувальники",
                Description = "Просто сильна карта"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Transport_S1.jpg",
                Name = "Транспорт",
                Description = "Ви можете перемістити одну зі своїх ненакритих карт в інший театр"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Escalation_S2.jpg",
                Name = "Ескалація",
                Description = " Усі ваші картки, що лежать долілиць, отримують силу 4"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Maneuver_S3.jpg",
                Name = "Маневр",
                Description = "Переверніть одну ненакриту картку в суміжному театрі"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Redeploy_S4.jpg",
                Name = "Передислокація",
                Description = "Поверніть у руку одну зі своїх ненакритих карт, що лежаті долялиць, і розіграйте карту"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Blockade_S5.jpg",
                Name = "Блокада",
                Description = "Якщо будь-хто із гравців розіграє " +
                "карту у суміжний театр, зайнятий як мінімум 3 іншими картами, то карта знищується"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Super_Battleship_S6.jpg",
                Name = "Суперлінкор",
                Description = "Просто сильна карта"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/First_Player.jpg",
                Name = "Переший генерал",
                Description = "Виграє нічиї"
            },
            new CardInfo
            {
                ImagePath = "/Resources/Cards/Second_Player.jpg",
                Name = "Другий генерал",
                Description = "Програє нічиї"
            },
        };
    }

    public void ToggleCardsList()
    {
        IsCardsListVisible = !IsCardsListVisible;
    }
    }
}
