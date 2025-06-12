using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Critters_at_War.Classes;
using Critters_at_War.Enums;

namespace Critters_at_War.Models
{
    public class GameManager : INotifyPropertyChanged
    {
        private Player _player1;
        private Player _player2;
        private Player _currentPlayer;
        private ObservableCollection<TheaterCard> _theaters;
        private Deck _deck;
        private bool _isGameOver;
        private const int VICTORY_POINTS_NEEDED = 12;
        private const int CARDS_PER_BATTLE = 6;

        public Player Player1
        {
            get => _player1;
            set
            {
                if (_player1 != value)
                {
                    _player1 = value;
                    OnPropertyChanged(nameof(Player1));
                }
            }
        }

        public Player Player2
        {
            get => _player2;
            set
            {
                if (_player2 != value)
                {
                    _player2 = value;
                    OnPropertyChanged(nameof(Player2));
                }
            }
        }

        public Player CurrentPlayer
        {
            get => _currentPlayer;
            set
            {
                if (_currentPlayer != value)
                {
                    _currentPlayer = value;
                    OnPropertyChanged(nameof(CurrentPlayer));
                }
            }
        }

        public ObservableCollection<TheaterCard> Theaters
        {
            get => _theaters;
            set
            {
                if (_theaters != value)
                {
                    _theaters = value;
                    OnPropertyChanged(nameof(Theaters));
                }
            }
        }

        public bool IsGameOver
        {
            get => _isGameOver;
            set
            {
                if (_isGameOver != value)
                {
                    _isGameOver = value;
                    OnPropertyChanged(nameof(IsGameOver));
                }
            }
        }

        public GameManager()
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            _deck = new Deck();
            Player1 = new Player { IsFirstPlayer = true };
            Player2 = new Player { IsFirstPlayer = false };
            CurrentPlayer = Player1;

            InitializeTheaters();
            DealInitialCards();
        }

        private void InitializeTheaters()
        {
            var theaters = new List<TheaterCard>
            {
                new TheaterCard(TheaterType.Air),
                new TheaterCard(TheaterType.Ground),
                new TheaterCard(TheaterType.Sea)
            };

            var rng = new Random();
            theaters = theaters.OrderBy(x => rng.Next()).ToList();

            Theaters = new ObservableCollection<TheaterCard>(theaters);
        }

        private void DealInitialCards()
        {
            _deck.Shuffle();

            for (int i = 0; i < CARDS_PER_BATTLE; i++)
            {
                Player1.AddCard(_deck.DrawCard());
                Player2.AddCard(_deck.DrawCard());
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}