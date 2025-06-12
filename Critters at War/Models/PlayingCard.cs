using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Critters_at_War.Enums;
using Critters_at_War.Models;

namespace Critters_at_War.Classes
{
    public class PlayingCard : INotifyPropertyChanged
    {
        private CardName _name;
        private CardValue _value;
        private CardType _type;
        private bool _isCardCovered;
        private bool _isFlipped;
        private CardAbility _ability;
        private string _imagePath;
        private bool _isSelected;
        private int _stackPosition;
        private bool _isAbilityTarget;

        public CardName Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public CardValue Value
        {
            get => _value;
            set
            {
                if (_value != value)
                {
                    _value = value;
                    OnPropertyChanged(nameof(Value));
                }
            }
        }

        public CardType Type
        {
            get => _type;
            set
            {
                if (_type != value)
                {
                    _type = value;
                    OnPropertyChanged(nameof(Type));
                }
            }
        }

        public CardAbility Ability
        {
            get => _ability;
            set
            {
                if (_ability != value)
                {
                    _ability = value;
                    OnPropertyChanged(nameof(Ability));
                }
            }
        }

        public bool IsCardCovered
        {
            get => _isCardCovered;
            set
            {
                if (_isCardCovered != value)
                {
                    _isCardCovered = value;
                    OnPropertyChanged(nameof(IsCardCovered));
                }
            }
        }

        public bool IsFlipped
        {
            get => _isFlipped;
            set
            {
                if (_isFlipped != value)
                {
                    _isFlipped = value;
                    OnPropertyChanged(nameof(IsFlipped));
                }
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
            }
        }

        public string ImagePath
        {
            get => _imagePath;
            private set
            {
                if (_imagePath != value)
                {
                    _imagePath = value;
                    OnPropertyChanged(nameof(ImagePath));
                }
            }
        }

        public int StackPosition
        {
            get => _stackPosition;
            set
            {
                if (_stackPosition != value)
                {
                    _stackPosition = value;
                    OnPropertyChanged(nameof(StackPosition));
                }
            }
        }

        public bool IsAbilityTarget
        {
            get => _isAbilityTarget;
            set
            {
                if (_isAbilityTarget != value)
                {
                    _isAbilityTarget = value;
                    OnPropertyChanged(nameof(IsAbilityTarget));
                }
            }
        }

        public PlayingCard(CardName name, CardValue value, CardType type, CardAbility ability = null)
        {
            Name = name;
            Value = value;
            Type = type;
            Ability = ability;
            ImagePath = $"/Resources/Cards/{name}.jpg";
            IsCardCovered = false;
            IsFlipped = false;
            IsSelected = false;
            IsAbilityTarget = false;
        }

        public void FlipCard()
        {
            IsFlipped = !IsFlipped;
            OnPropertyChanged(nameof(IsFlipped));
        }

        public void ExecuteAbility(TheaterCard theater, Player player)
        {
            if (Ability != null && !IsFlipped)
            {
                Ability.ExecuteAbility(this, theater, player);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
