using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Critters_at_War.Enums;

namespace Critters_at_War.Classes
{
    public class TheaterCard : INotifyPropertyChanged
    {
        private TheaterType _type;
        private string _imagePath;
        private ObservableCollection<PlayingCard> _player1Cards;
        private ObservableCollection<PlayingCard> _player2Cards;
        private int _player1TotalStrength;
        private int _player1BonusStrength;
        private int _player2TotalStrength;
        private int _player2BonusStrength;
        private bool _canPlaySelectedCard;
        public TheaterType Type
        {
            get { return _type; }
            set 
            { 
                if (_type != value) 
                { 
                    _type = value; 
                    OnPropertyChanged(nameof(Type));
                    UpdateImagePath();
                } 
            }
        }

        public string ImagePath
        {
            get { return _imagePath; }
            private set
            {
                if (_imagePath != value)
                {
                    _imagePath = value;
                    OnPropertyChanged(nameof(ImagePath));
                }
            }
        }

        public ObservableCollection<PlayingCard> Player1Cards
        {
            get { return _player1Cards; }
            set { if (_player1Cards != value) { _player1Cards = value; OnPropertyChanged(nameof(Player1Cards)); } }
        }

        public ObservableCollection<PlayingCard> Player2Cards
        {
            get { return _player2Cards; }
            set { if (_player2Cards != value) { _player2Cards = value; OnPropertyChanged(nameof(Player2Cards)); } }
        }

        
        public int Player1TotalStrength
        {
            get { return _player1TotalStrength; }
            set { if (_player1TotalStrength != value) { _player1TotalStrength = value; OnPropertyChanged(nameof(Player1TotalStrength)); } }
        }

        public int Player1BonusStrength
        {
            get { return _player1BonusStrength; }
            set 
            {
                if (_player1BonusStrength != value)
                {
                    _player1BonusStrength = value;
                    OnPropertyChanged(nameof(Player1BonusStrength));
                }
            }
        }

        
        public int Player2TotalStrength
        {
            get { return _player2TotalStrength; }
            set { if (_player2TotalStrength != value) { _player2TotalStrength = value; OnPropertyChanged(nameof(Player2TotalStrength)); } }
        }

       
        public int Player2BonusStrength
        {
            get { return _player2BonusStrength; }
            set
            {
                if (_player2BonusStrength != value)
                {
                    _player2BonusStrength = value;
                    OnPropertyChanged(nameof(Player2BonusStrength));
                }
            }
        }

        public bool CanPlaySelectedCard
        {
            get { return _canPlaySelectedCard; }
            set 
            { 
                if (_canPlaySelectedCard != value)
                {
                    _canPlaySelectedCard = value;
                    OnPropertyChanged(nameof(CanPlaySelectedCard));
                }
            }
        }

        public TheaterCard(TheaterType type)
        {
            Type = type;
            Player1Cards = new ObservableCollection<PlayingCard>();
            Player2Cards = new ObservableCollection<PlayingCard>();
            Player1TotalStrength = 0;
            Player2TotalStrength = 0;
            Player1BonusStrength = 0;
            Player2BonusStrength = 0;
            CanPlaySelectedCard = false;
            
            UpdateImagePath();
        }

        private void UpdateImagePath()
        {
            string theaterName = Type == TheaterType.Ground ? "Land" : Type.ToString();
            ImagePath = $"/Resources/Theaters/{theaterName}.jpg";
        }

        public void AddCard(PlayingCard card, bool isFirstPlayer)
        {
            if (isFirstPlayer)
            {
                Player1Cards.Add(card);
            }
            else
            {
                Player2Cards.Add(card);
            }
        }

        public void RecalculateStrength(bool forFirstPlayer, bool isEscalationActive)
        {
            if (forFirstPlayer)
            {
                Player1TotalStrength = CalculatePlayerStrength(Player1Cards, true, isEscalationActive) + Player1BonusStrength;
                OnPropertyChanged(nameof(Player1TotalStrength));
            }
            else
            {
                Player2TotalStrength = CalculatePlayerStrength(Player2Cards, false, isEscalationActive) + Player2BonusStrength;
                OnPropertyChanged(nameof(Player2TotalStrength));
            }
        }

        private int CalculatePlayerStrength(ObservableCollection<PlayingCard> cards, bool isForPlayer1, bool isEscalationActive)
        {
            if (!cards.Any())
            {
                return 0;
            }

            PlayingCard coverFireCard;
            if (isForPlayer1)
            {
                coverFireCard = cards
                    .Where(c => c.Name == CardName.Cover_Fire_L4 && !c.IsFlipped)
                    .OrderByDescending(c => c.StackPosition)
                    .FirstOrDefault();
            }
            else
            {
                coverFireCard = cards
                    .Where(c => c.Name == CardName.Cover_Fire_L4 && !c.IsFlipped)
                    .OrderBy(c => c.StackPosition)
                    .FirstOrDefault();
            }

            int strength = 0;
            int faceDownStrength = isEscalationActive ? 4 : 2;

            if (coverFireCard == null)
            {
                foreach (var card in cards)
                {
                    strength += card.IsFlipped ? faceDownStrength : (int)card.Value;
                }
            }
            else
            {
                int coverFirePosition = coverFireCard.StackPosition;
                foreach (var card in cards)
                {
                    
                    bool isUnderCoverFire = isForPlayer1 ? card.StackPosition < coverFirePosition : card.StackPosition > coverFirePosition;
                    
                    if (isUnderCoverFire)
                    {
                        strength += 4;
                    }
                    else
                    {
                        strength += card.IsFlipped ? faceDownStrength : (int)card.Value;
                    }
                }
            }
            return strength;
        }

        public void Reset()
        {
            Player1Cards.Clear();
            Player2Cards.Clear();
            Player1TotalStrength = 0;
            Player2TotalStrength = 0;
            Player1BonusStrength = 0;
            Player2BonusStrength = 0;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
