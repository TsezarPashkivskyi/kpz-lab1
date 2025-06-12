using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Critters_at_War.Classes;

namespace Critters_at_War.Models
{
    public class Player : INotifyPropertyChanged
    {
        private bool _isFirstPlayer;
        public bool IsFirstPlayer
        {
            get { return _isFirstPlayer; }
            set { if (_isFirstPlayer != value) { _isFirstPlayer = value; OnPropertyChanged(nameof(IsFirstPlayer)); } }
        }
        private short _points;
        public short Points
        {
            get { return _points; }
            set { if (_points != value) { _points = value; OnPropertyChanged(nameof(Points)); } }
        }

        private ObservableCollection<PlayingCard> _cardsInHand;
        public ObservableCollection<PlayingCard> CardsInHand
        {
            get { return _cardsInHand; }
            set { if (_cardsInHand != value) { _cardsInHand = value; OnPropertyChanged(nameof(CardsInHand)); } }
        }

        private PlayingCard _generalCard;
        public PlayingCard GeneralCard
        {
            get { return _generalCard; }
            set { if (_generalCard != value) { _generalCard = value; OnPropertyChanged(nameof(GeneralCard)); } }
        }

        public Player()
        {
            CardsInHand = new ObservableCollection<PlayingCard>();
            Points = 0;
        }

        public void AddCard(PlayingCard card)
        {
            CardsInHand.Add(card);
        }

        public void RemoveCard(PlayingCard card)
        {
            CardsInHand.Remove(card);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        
        public static int CalculateSurrenderPoints(int remainingCards, bool wasFirstPlayer)
        {
            if (wasFirstPlayer)
            {
                if (remainingCards >= 5) return 2;
                if (remainingCards >= 2 && remainingCards <= 4) return 3;
                if (remainingCards == 1) return 4;
                return 6;
            }
            else
            {
                if (remainingCards >= 6) return 2;
                if (remainingCards >= 3 && remainingCards <= 5) return 3;
                if (remainingCards == 2) return 4;
                if (remainingCards <= 1) return 6;
                return 0;
            }
        }
    }
}
