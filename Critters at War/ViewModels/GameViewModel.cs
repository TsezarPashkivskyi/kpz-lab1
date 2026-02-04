using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Critters_at_War.Classes;
using Critters_at_War.Resources;
using Critters_at_War.Enums;
using Critters_at_War.Models;
using System.Windows.Threading;
using System.Windows;
using System.ComponentModel;

namespace Critters_at_War.ViewModels
{
    public class GameViewModel : BaseViewModel
    {
        private readonly NavigationService _navigationService;
        private readonly Random _rng = new Random();
        private readonly GameManager _gameManager;
        private Deck _mainDeck;
        private PlayingCard _reinforceCard;
        private PlayingCard _cardToMove;
        private ObservableCollection<TheaterCard> _theaterCards;
        private ObservableCollection<PlayingCard> _player1Cards = new ObservableCollection<PlayingCard>();
        private ObservableCollection<PlayingCard> _player2Cards = new ObservableCollection<PlayingCard>();
        private PlayingCard _player1GeneralCard;
        private PlayingCard _player2GeneralCard;
        private PlayingCard _abilitySourceCard;
        private TheaterCard _selectedTheater;
        private TheaterCard _abilitySourceTheater;
        private Player _winner;
        private bool _isPlayer1Turn = true;
        private bool _isWaitingForTurnAccept = false;
        private bool _hasMadeMove = false;
        private bool _canPlaySelectedCard;
        private bool _isGameOver;
        private bool _isBattleOver;
        private bool _showSurrenderDialog;
        private bool _isPlayer1FirstInBattle = true;
        private AbilityState _currentAbilityState = AbilityState.None;
        private bool _isAirDropActiveForPlayer1 = false;
        private bool _isAirDropActiveForPlayer2 = false;
        private bool _isEscalationActiveForPlayer1 = false;
        private bool _isEscalationActiveForPlayer2 = false;

        public PlayingCard Player1GeneralCard
        {
            get => _player1GeneralCard;
            set
            {
                if (_player1GeneralCard != value)
                {
                    _player1GeneralCard = value;
                    OnPropertyChanged(nameof(Player1GeneralCard));
                }
            }
        }

        public PlayingCard Player2GeneralCard
        {
            get => _player2GeneralCard;
            set
            {
                if (_player2GeneralCard != value)
                {
                    _player2GeneralCard = value;
                    OnPropertyChanged(nameof(Player2GeneralCard));
                }
            }
        }

        public bool IsPlayer1Turn
        {
            get => _isPlayer1Turn;
            set
            {
                if (_isPlayer1Turn != value)
                {
                    _isPlayer1Turn = value;
                    OnPropertyChanged(nameof(IsPlayer1Turn));
                    OnPropertyChanged(nameof(CanEndTurn));
                    OnPropertyChanged(nameof(ShowEndTurnButton));
                    OnPropertyChanged(nameof(ShowAcceptTurnButton));
                    OnPropertyChanged(nameof(CanInteractWithPlayer1Cards));
                    OnPropertyChanged(nameof(CanInteractWithPlayer2Cards));
                    OnPropertyChanged(nameof(CanSurrender));
                }
            }
        }

        public bool IsWaitingForTurnAccept
        {
            get => _isWaitingForTurnAccept;
            set
            {
                if (_isWaitingForTurnAccept != value)
                {
                    _isWaitingForTurnAccept = value;
                    OnPropertyChanged(nameof(IsWaitingForTurnAccept));
                    OnPropertyChanged(nameof(ShowEndTurnButton));
                    OnPropertyChanged(nameof(ShowAcceptTurnButton));
                    OnPropertyChanged(nameof(CanInteractWithPlayer1Cards));
                    OnPropertyChanged(nameof(CanInteractWithPlayer2Cards));
                    OnPropertyChanged(nameof(CanSurrender));
                }
            }
        }

        public bool HasMadeMove
        {
            get => _hasMadeMove;
            set
            {
                if (_hasMadeMove != value)
                {
                    _hasMadeMove = value;
                    OnPropertyChanged(nameof(HasMadeMove));
                    OnPropertyChanged(nameof(CanEndTurn));
                    OnPropertyChanged(nameof(CanInteractWithPlayer1Cards));
                    OnPropertyChanged(nameof(CanInteractWithPlayer2Cards));
                    OnPropertyChanged(nameof(CanSurrender));
                }
            }
        }

        public bool CanEndTurn => HasMadeMove && !IsWaitingForTurnAccept;
        public bool ShowEndTurnButton => (!IsWaitingForTurnAccept && CurrentAbilityState != AbilityState.AwaitingTransportSourceCard) || (!IsWaitingForTurnAccept && !HasMadeMove);
        public bool ShowAcceptTurnButton => IsWaitingForTurnAccept;
        public bool CanSurrender => ((IsPlayer1Turn && CanInteractWithPlayer1Cards) || (!IsPlayer1Turn && CanInteractWithPlayer2Cards)) && !IsGameOver;

        public bool CanInteractWithPlayer1Cards => IsPlayer1Turn && !IsWaitingForTurnAccept && !HasMadeMove && !IsTargetingForAbility;
        public bool CanInteractWithPlayer2Cards => !IsPlayer1Turn && !IsWaitingForTurnAccept && !HasMadeMove && !IsTargetingForAbility;

        public ObservableCollection<PlayingCard> Player1Cards
        {
            get => _player1Cards;
            set
            {
                if (_player1Cards != value)
                {
                    _player1Cards = value;
                    OnPropertyChanged(nameof(Player1Cards));
                }
            }
        }

        public ObservableCollection<PlayingCard> Player2Cards
        {
            get => _player2Cards;
            set
            {
                if (_player2Cards != value)
                {
                    _player2Cards = value;
                    OnPropertyChanged(nameof(Player2Cards));
                }
            }
        }

        public ObservableCollection<TheaterCard> TheaterCards
        {
            get => _theaterCards;
            set
            {
                if (_theaterCards != value)
                {
                    _theaterCards = value;
                    OnPropertyChanged(nameof(TheaterCards));
                }
            }
        }

        public bool CanPlaySelectedCard
        {
            get => _canPlaySelectedCard;
            set
            {
                if (_canPlaySelectedCard != value)
                {
                    _canPlaySelectedCard = value;
                    OnPropertyChanged(nameof(CanPlaySelectedCard));
                }
            }
        }

        public int Player1Points => _gameManager.Player1.Points;
        public int Player2Points => _gameManager.Player2.Points;

        public TheaterCard SelectedTheater
        {
            get => _selectedTheater;
            set
            {
                if (_selectedTheater != value)
                {
                    _selectedTheater = value;
                    OnPropertyChanged(nameof(SelectedTheater));
                    if (CurrentAbilityState == AbilityState.AwaitingReinforceTarget)
                    {
                        ExecuteReinforcePlacement();
                    }
                    else if (CurrentAbilityState == AbilityState.AwaitingTransportDestinationTheater)
                    {
                        ExecuteTransportMove();
                    }
                    else
                    {
                        UpdateCanPlaySelectedCard();
                        TryPlayCard();
                    }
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

        public bool IsBattleOver
        {
            get => _isBattleOver;
            set
            {
                if (_isBattleOver != value)
                {
                    _isBattleOver = value;
                    OnPropertyChanged(nameof(IsBattleOver));
                }
            }
        }

        public Player Winner
        {
            get => _winner;
            set
            {
                if (_winner != value)
                {
                    _winner = value;
                    OnPropertyChanged(nameof(Winner));
                }
            }
        }

        public bool ShowSurrenderDialog
        {
            get => _showSurrenderDialog;
            set
            {
                if (_showSurrenderDialog != value)
                {
                    _showSurrenderDialog = value;
                    OnPropertyChanged(nameof(ShowSurrenderDialog));
                }
            }
        }

        public AbilityState CurrentAbilityState
        {
            get => _currentAbilityState;
            set
            {
                if (_currentAbilityState != value)
                {
                    _currentAbilityState = value;
                    OnPropertyChanged(nameof(CurrentAbilityState));
                    OnPropertyChanged(nameof(IsTargetingForAbility));
                    OnPropertyChanged(nameof(CanInteractWithPlayer1Cards));
                    OnPropertyChanged(nameof(CanInteractWithPlayer2Cards));
                    OnPropertyChanged(nameof(ShowEndTurnButton));
                }
            }
        }
        public bool IsTargetingForAbility => CurrentAbilityState != AbilityState.None;

        public ICommand SelectCardCommand { get; }
        public ICommand GoMenu { get; }
        public ICommand SelectTheaterCommand { get; }
        public ICommand EndTurnCommand { get; }
        public ICommand AcceptTurnCommand { get; }
        public ICommand FlipCardCommand { get; }
        public ICommand SelectTargetCommand { get; }
        public ICommand StartNewBattleCommand { get; }
        public ICommand StartNewGameCommand { get; }
        public ICommand SurrenderCommand { get; }
        public ICommand ConfirmSurrenderCommand { get; }
        public ICommand CancelSurrenderCommand { get; }

        private PlayingCard _selectedCard;
        public PlayingCard SelectedCard
        {
            get => _selectedCard;
            set
            {
                if (CurrentAbilityState == AbilityState.AwaitingTransportSourceCard)
                {
                    if (value != null && value.IsAbilityTarget)
                    {
                        ExecuteAbilityOnTarget(value);
                    }
                    return;
                }

                if ((IsPlayer1Turn && !CanInteractWithPlayer1Cards) || (!IsPlayer1Turn && !CanInteractWithPlayer2Cards))
                {
                    return;
                }

                if (_selectedCard == value)
                {
                    if (_selectedCard != null) _selectedCard.IsSelected = false;
                    _selectedCard = null;
                }
                else
                {
                    if (_selectedCard != null) _selectedCard.IsSelected = false;
                    _selectedCard = value;
                    if (_selectedCard != null) _selectedCard.IsSelected = true;
                }
                OnPropertyChanged(nameof(SelectedCard));
                if (CurrentAbilityState != AbilityState.AwaitingReinforceTarget)
                {
                    UpdateTheaterHighlighting();
                }
            }
        }

        public GameViewModel(NavigationService navigationService)
        {
            _navigationService = navigationService;
            _gameManager = new GameManager();
            GoMenu = new RelayCommand(_ => _navigationService.GoBack());

            SelectCardCommand = new RelayCommand(card => SelectedCard = card as PlayingCard,
                card => ((IsPlayer1Turn && CanInteractWithPlayer1Cards) || (!IsPlayer1Turn && CanInteractWithPlayer2Cards)) || CurrentAbilityState == AbilityState.AwaitingTransportSourceCard);

            SelectTheaterCommand = new RelayCommand(theater => SelectedTheater = theater as TheaterCard,
                _ => (CurrentAbilityState == AbilityState.None && !HasMadeMove && !IsWaitingForTurnAccept) || CurrentAbilityState == AbilityState.AwaitingReinforceTarget || CurrentAbilityState == AbilityState.AwaitingTransportDestinationTheater);

            EndTurnCommand = new RelayCommand(_ => EndTurn(), _ => CanEndTurn || CurrentAbilityState == AbilityState.AwaitingTransportSourceCard);
            AcceptTurnCommand = new RelayCommand(_ => AcceptTurn());

            FlipCardCommand = new RelayCommand(card => FlipCard(card as PlayingCard),
                card => ((IsPlayer1Turn && CanInteractWithPlayer1Cards) || (!IsPlayer1Turn && CanInteractWithPlayer2Cards)) && !IsTargetingForAbility);

            SelectTargetCommand = new RelayCommand(target => ExecuteAbilityOnTarget(target as PlayingCard),
                target => IsTargetingForAbility && (target as PlayingCard)?.IsAbilityTarget == true);

            StartNewBattleCommand = new RelayCommand(_ => StartNewBattle());
            StartNewGameCommand = new RelayCommand(_ => StartNewGame());
            SurrenderCommand = new RelayCommand(_ => ShowSurrenderConfirmation(), _ => CanSurrender && !IsTargetingForAbility);
            ConfirmSurrenderCommand = new RelayCommand(_ => ExecuteSurrender());
            CancelSurrenderCommand = new RelayCommand(_ => ShowSurrenderDialog = false);

            StartNewGame();
        }

        private void InitializeGame()
        {
            Player1Cards = new ObservableCollection<PlayingCard>();
            Player2Cards = new ObservableCollection<PlayingCard>();

            for (int i = 0; i < 6; i++)
            {
                if (_mainDeck != null && _mainDeck.CardsRemaining > 0) Player1Cards.Add(_mainDeck.DrawCard());
                if (_mainDeck != null && _mainDeck.CardsRemaining > 0) Player2Cards.Add(_mainDeck.DrawCard());
            }

            UpdateCardsVisibility();

            var theaters = new[] { TheaterType.Air, TheaterType.Ground, TheaterType.Sea }
                .Select(t => new TheaterCard(t))
                .OrderBy(_ => _rng.Next())
                .ToList();
            TheaterCards = new ObservableCollection<TheaterCard>(theaters);

            HasMadeMove = false;
            SelectedCard = null;
            SelectedTheater = null;

            OnPropertyChanged(nameof(IsPlayer1Turn));
            OnPropertyChanged(nameof(CanInteractWithPlayer1Cards));
            OnPropertyChanged(nameof(CanInteractWithPlayer2Cards));
        }

        private void CheckBattleEnd()
        {
            if (Player1Cards.Count == 0 && Player2Cards.Count == 0 && CurrentAbilityState == AbilityState.None)
            {
                EndBattle();
            }
        }

        private void EndBattle()
        {
            IsBattleOver = true;

            int player1Theaters = 0;
            int player2Theaters = 0;

            foreach (var theater in TheaterCards)
            {
                if (theater.Player1TotalStrength > theater.Player2TotalStrength)
                {
                    player1Theaters++;
                }
                else if (theater.Player2TotalStrength > theater.Player1TotalStrength)
                {
                    player2Theaters++;
                }
                else
                {
                    if (_isPlayer1FirstInBattle)
                    {
                        player1Theaters++;
                    }
                    else
                    {
                        player2Theaters++;
                    }
                }
            }

            if (player1Theaters >= 2)
            {
                _gameManager.Player1.Points += 6;
                Winner = _gameManager.Player1;
            }
            else if (player2Theaters >= 2)
            {
                _gameManager.Player2.Points += 6;
                Winner = _gameManager.Player2;
            }

            if (_gameManager.Player1.Points >= 12 || _gameManager.Player2.Points >= 12)
            {
                IsGameOver = true;
            }
            else
            {
                StartNewBattle();
            }

            OnPropertyChanged(nameof(Player1Points));
            OnPropertyChanged(nameof(Player2Points));
        }

        private void StartNewBattle()
        {
            foreach (var theater in TheaterCards.Where(t => t != null))
            {
                theater.Player1Cards.Clear();
                theater.Player2Cards.Clear();
                theater.Player1BonusStrength = 0;
                theater.Player2BonusStrength = 0;
                theater.Player1TotalStrength = 0;
                theater.Player2TotalStrength = 0;
            }

            _mainDeck = new Deck();
            _mainDeck.Shuffle();

            _isPlayer1FirstInBattle = !_isPlayer1FirstInBattle;
            IsPlayer1Turn = _isPlayer1FirstInBattle;

            if (_isPlayer1FirstInBattle)
            {
                Player1GeneralCard = new PlayingCard(CardName.First_Player, CardValue.Zero, CardType.General);
                Player2GeneralCard = new PlayingCard(CardName.Second_Player, CardValue.Zero, CardType.General);
            }
            else
            {
                Player1GeneralCard = new PlayingCard(CardName.Second_Player, CardValue.Zero, CardType.General);
                Player2GeneralCard = new PlayingCard(CardName.First_Player, CardValue.Zero, CardType.General);
            }

            IsBattleOver = false;
            Winner = null;
            HasMadeMove = false;
            IsWaitingForTurnAccept = false;
            _isAirDropActiveForPlayer1 = false;
            _isAirDropActiveForPlayer2 = false;
            _isEscalationActiveForPlayer1 = false;
            _isEscalationActiveForPlayer2 = false;

            InitializeGame();
        }

        private void StartNewGame()
        {
            _gameManager.Player1.Points = 0;
            _gameManager.Player2.Points = 0;

            _mainDeck = new Deck();
            _mainDeck.Shuffle();

            Player1GeneralCard = new PlayingCard(CardName.First_Player, CardValue.Zero, CardType.General);
            Player2GeneralCard = new PlayingCard(CardName.Second_Player, CardValue.Zero, CardType.General);

            IsPlayer1Turn = true;
            _isPlayer1FirstInBattle = true;

            IsGameOver = false;
            IsBattleOver = false;
            Winner = null;
            HasMadeMove = false;
            IsWaitingForTurnAccept = false;
            CurrentAbilityState = AbilityState.None;
            _isAirDropActiveForPlayer1 = false;
            _isAirDropActiveForPlayer2 = false;
            _isEscalationActiveForPlayer1 = false;
            _isEscalationActiveForPlayer2 = false;

            InitializeGame();

            OnPropertyChanged(nameof(Player1Points));
            OnPropertyChanged(nameof(Player2Points));
            OnPropertyChanged(nameof(IsPlayer1Turn));
            OnPropertyChanged(nameof(CanInteractWithPlayer1Cards));
            OnPropertyChanged(nameof(CanInteractWithPlayer2Cards));
        }
        private void UpdateCardsVisibility()
        {
            foreach (var card in Player1Cards)
            {
                card.IsFlipped = !IsPlayer1Turn;
            }
            foreach (var card in Player2Cards)
            {
                card.IsFlipped = IsPlayer1Turn;
            }

            OnPropertyChanged(nameof(CanInteractWithPlayer1Cards));
            OnPropertyChanged(nameof(CanInteractWithPlayer2Cards));
        }

        private void TryPlayCard()
        {
            if (SelectedCard != null && SelectedTheater != null && CurrentAbilityState == AbilityState.None)
            {
                var currentPlayerCards = IsPlayer1Turn ? Player1Cards : Player2Cards;
                var playedCard = SelectedCard;

                bool wasAirDropActive = IsPlayer1Turn ? _isAirDropActiveForPlayer1 : _isAirDropActiveForPlayer2;

                bool canPlayCard = CanPlayCardInTheater(playedCard, SelectedTheater);

                if (currentPlayerCards.Contains(playedCard) && !HasMadeMove && !IsWaitingForTurnAccept && canPlayCard)
                {
                    if (wasAirDropActive)
                    {
                        if (IsPlayer1Turn) _isAirDropActiveForPlayer1 = false;
                        else _isAirDropActiveForPlayer2 = false;
                    }

                    bool wasFlipped = playedCard.IsFlipped;
                    var targetTheater = SelectedTheater;

                    if (IsPlayer1Turn)
                    {
                        playedCard.StackPosition = targetTheater.Player1Cards.Count;
                        targetTheater.AddCard(playedCard, true);
                    }
                    else
                    {
                        foreach (var card in targetTheater.Player2Cards) card.StackPosition++;
                        playedCard.StackPosition = 0;
                        targetTheater.AddCard(playedCard, false);
                    }

                    playedCard.IsFlipped = wasFlipped;
                    currentPlayerCards.Remove(playedCard);

                    SelectedCard = null;
                    SelectedTheater = null;

                    bool blockadeTriggered = CheckBlockade(playedCard, targetTheater);

                    if (blockadeTriggered)
                    {
                        HasMadeMove = true;
                    }
                    else
                    {
                        bool isContainmentActive = TheaterCards.SelectMany(t => t.Player1Cards.Concat(t.Player2Cards))  
                                                           .Any(c => c.Name == CardName.Containment_A5 && !c.IsFlipped);

                        if (wasFlipped && isContainmentActive)
                        {
                            if (IsPlayer1Turn)
                            {
                                targetTheater.Player1Cards.Remove(playedCard);
                            }
                            else
                            {
                                targetTheater.Player2Cards.Remove(playedCard);
                            }
                            _mainDeck.AddCardToBottom(playedCard);
                            HasMadeMove = true;
                        }
                        else
                        {
                            var cardName = playedCard.Name;
                            if (!wasFlipped)
                            {
                                if (cardName.ToString().StartsWith("Maneuver") || cardName == CardName.Ambush_L2)
                                {
                                    CurrentAbilityState = AbilityState.AwaitingFlipTarget;
                                    EnterAbilityTargetingMode(playedCard, targetTheater);
                                }
                                else if (cardName == CardName.Disrupt_L5)
                                {
                                    CurrentAbilityState = AbilityState.AwaitingDisruptPlayer1Target;
                                    EnterAbilityTargetingMode(playedCard, targetTheater);
                                }
                                else if (cardName == CardName.Reinforce_L1)
                                {
                                    if (_mainDeck.CardsRemaining > 0)
                                    {
                                        _reinforceCard = _mainDeck.DrawCard();
                                        _reinforceCard.IsFlipped = true;

                                        currentPlayerCards.Add(_reinforceCard);
                                        this.SelectedCard = _reinforceCard;

                                        CurrentAbilityState = AbilityState.AwaitingReinforceTarget;
                                        EnterAbilityTargetingMode(playedCard, targetTheater);
                                    }
                                    else
                                    {
                                        HasMadeMove = true;
                                    }
                                }
                                else if (cardName == CardName.Transport_S1)
                                {
                                    HasMadeMove = true;
                                    CurrentAbilityState = AbilityState.AwaitingTransportSourceCard;
                                    EnterAbilityTargetingMode(playedCard, targetTheater);
                                }
                                else if (cardName == CardName.Air_Drop_A2)
                                {
                                    if (IsPlayer1Turn) _isAirDropActiveForPlayer1 = true;
                                    else _isAirDropActiveForPlayer2 = true;
                                    HasMadeMove = true;
                                }
                                else if (cardName == CardName.Redeploy_S4)
                                {
                                    CurrentAbilityState = AbilityState.AwaitingRedeployTarget;
                                    EnterAbilityTargetingMode(playedCard, targetTheater);
                                }
                                else
                                {
                                    HasMadeMove = true;
                                }
                            }
                            else
                            {
                                HasMadeMove = true;
                            }
                        }
                    }

                    UpdateAllStrengths();
                    if (CurrentAbilityState == AbilityState.None)
                    {
                        CheckBattleEnd();
                    }
                }
            }
        }

        private void EndTurn()
        {
            if (CurrentAbilityState == AbilityState.AwaitingTransportSourceCard)
            {
                EndAbility();
            }

            if (!CanEndTurn) return;

            var currentPlayerCards = IsPlayer1Turn ? Player1Cards : Player2Cards;
            foreach (var card in currentPlayerCards)
            {
                card.IsFlipped = true;
            }

            IsWaitingForTurnAccept = true;
            HasMadeMove = false;
        }

        private void AcceptTurn()
        {
            IsWaitingForTurnAccept = false;
            HasMadeMove = false;
            IsPlayer1Turn = !IsPlayer1Turn;

            UpdateCardsVisibility();

            if (SelectedCard != null)
            {
                SelectedCard.IsSelected = false;
                SelectedCard = null;
            }
            SelectedTheater = null;
        }

        private bool CanPlayCardInTheater(PlayingCard card, TheaterCard theater)
        {
            if (card == null || theater == null) return false;
            if (IsPlayer1Turn && _isAirDropActiveForPlayer1) return true;
            if (!IsPlayer1Turn && _isAirDropActiveForPlayer2) return true;

            bool isAerodromeActive = IsPlayer1Turn
                ? TheaterCards.SelectMany(t => t.Player1Cards).Any(c => c.Name == CardName.Aerodrome_A4 && !c.IsFlipped)
                : TheaterCards.SelectMany(t => t.Player2Cards).Any(c => c.Name == CardName.Aerodrome_A4 && !c.IsFlipped);

            if (isAerodromeActive && (int)card.Value <= 3)
            {
                return true;
            }

            return card.IsFlipped || (card.Type.ToString() == theater.Type.ToString());
        }

        private void UpdateCanPlaySelectedCard()
        {
            if (SelectedTheater == null) return;
            CanPlaySelectedCard = CanPlayCardInTheater(SelectedCard, SelectedTheater);
        }

        private void UpdateTheaterHighlighting()
        {
            foreach (var theater in TheaterCards)
            {
                theater.CanPlaySelectedCard = CanPlayCardInTheater(SelectedCard, theater);
            }
        }

        private void FlipCard(PlayingCard card)
        {
            if (card != null && ((IsPlayer1Turn && CanInteractWithPlayer1Cards) || (!IsPlayer1Turn && CanInteractWithPlayer2Cards)))
            {
                card.FlipCard();

                if (card == SelectedCard)
                {
                    UpdateTheaterHighlighting();
                }
            }
        }

        private void EnterAbilityTargetingMode(PlayingCard sourceCard, TheaterCard sourceTheater)
        {
            _abilitySourceCard = sourceCard;
            _abilitySourceTheater = sourceTheater;

            switch (CurrentAbilityState)
            {
                case AbilityState.AwaitingFlipTarget:
                    if (sourceCard.Name.ToString().StartsWith("Maneuver")) HighlightManeuverTargets();
                    else if (sourceCard.Name == CardName.Ambush_L2) HighlightAmbushTargets();
                    break;
                case AbilityState.AwaitingDisruptPlayer1Target:
                    HighlightDisruptPlayer1Targets();
                    break;
                case AbilityState.AwaitingReinforceTarget:
                    HighlightReinforceTargets();
                    break;
                case AbilityState.AwaitingTransportSourceCard:
                    HighlightTransportSourceCards();
                    break;
                case AbilityState.AwaitingRedeployTarget:
                    HighlightRedeployTargets();
                    break;
            }

            bool hasTargets = TheaterCards.SelectMany(t => t.Player1Cards.Concat(t.Player2Cards)).Any(c => c.IsAbilityTarget)
                              || TheaterCards.Any(t => t.CanPlaySelectedCard);
            if (!hasTargets)
            {
                HandleNoAbilityTargets();
            }
        }

        private void HandleNoAbilityTargets()
        {
            switch (CurrentAbilityState)
            {
                case AbilityState.AwaitingFlipTarget:
                case AbilityState.AwaitingDisruptPlayer2Target:
                case AbilityState.AwaitingTransportSourceCard:
                case AbilityState.AwaitingTransportDestinationTheater:
                case AbilityState.AwaitingRedeployTarget:
                    EndAbility();
                    break;
                case AbilityState.AwaitingDisruptPlayer1Target:
                    var currentPlayerHand = IsPlayer1Turn ? Player1Cards : Player2Cards;
                    foreach (var cardInHand in currentPlayerHand) cardInHand.IsFlipped = true;

                    CurrentAbilityState = AbilityState.AwaitingDisruptPlayer2Target;
                    HighlightDisruptPlayer2Targets();

                    if (!TheaterCards.SelectMany(t => t.Player1Cards.Concat(t.Player2Cards)).Any(c => c.IsAbilityTarget))
                    {
                        EndAbility();
                    }
                    break;
                case AbilityState.AwaitingReinforceTarget:
                    if (_reinforceCard != null)
                    {
                        var hand = IsPlayer1Turn ? Player1Cards : Player2Cards;
                        hand.Remove(_reinforceCard);
                        _reinforceCard = null;
                    }
                    SelectedCard = null;
                    EndAbility();
                    break;
            }
        }

        private PlayingCard GetUncoveredCard(ObservableCollection<PlayingCard> cards, bool forPlayer1)
        {
            if (!cards.Any()) return null;

            return forPlayer1
                ? cards.OrderByDescending(c => c.StackPosition).FirstOrDefault()
                : cards.OrderBy(c => c.StackPosition).FirstOrDefault();
        }

        private void HighlightManeuverTargets()
        {
            ClearAbilityTargetHighlights();
            int sourceTheaterIndex = TheaterCards.IndexOf(_abilitySourceTheater);
            if (sourceTheaterIndex == -1) return;

            List<TheaterCard> adjacentTheaters = new List<TheaterCard>();
            if (sourceTheaterIndex > 0) adjacentTheaters.Add(TheaterCards[sourceTheaterIndex - 1]);
            if (sourceTheaterIndex < TheaterCards.Count - 1) adjacentTheaters.Add(TheaterCards[sourceTheaterIndex + 1]);

            foreach (var theater in adjacentTheaters)
            {
                var p1Top = GetUncoveredCard(theater.Player1Cards, true);
                if (p1Top != null) p1Top.IsAbilityTarget = true;

                var p2Top = GetUncoveredCard(theater.Player2Cards, false);
                if (p2Top != null) p2Top.IsAbilityTarget = true;
            }
        }

        private void HighlightAmbushTargets()
        {
            ClearAbilityTargetHighlights();
            foreach (var theater in TheaterCards)
            {
                var p1Top = GetUncoveredCard(theater.Player1Cards, true);
                if (p1Top != null) p1Top.IsAbilityTarget = true;

                var p2Top = GetUncoveredCard(theater.Player2Cards, false);
                if (p2Top != null) p2Top.IsAbilityTarget = true;
            }
        }

        private void HighlightDisruptPlayer1Targets()
        {
            ClearAbilityTargetHighlights();
            foreach (var theater in TheaterCards)
            {
                var cardSet = IsPlayer1Turn ? theater.Player1Cards : theater.Player2Cards;
                var topCard = GetUncoveredCard(cardSet, IsPlayer1Turn);
                if (topCard != null && topCard != _abilitySourceCard)
                {
                    topCard.IsAbilityTarget = true;
                }
            }
        }

        private void HighlightDisruptPlayer2Targets()
        {
            ClearAbilityTargetHighlights();
            foreach (var theater in TheaterCards)
            {
                var topCard = GetUncoveredCard(IsPlayer1Turn ? theater.Player2Cards : theater.Player1Cards, !IsPlayer1Turn);
                if (topCard != null)
                {
                    topCard.IsAbilityTarget = true;
                }
            }
        }

        private void HighlightReinforceTargets()
        {
            ClearTheaterHighlighting();
            int sourceTheaterIndex = TheaterCards.IndexOf(_abilitySourceTheater);
            if (sourceTheaterIndex == -1) return;

            List<TheaterCard> adjacentTheaters = new List<TheaterCard>();
            if (sourceTheaterIndex > 0) adjacentTheaters.Add(TheaterCards[sourceTheaterIndex - 1]);
            if (sourceTheaterIndex < TheaterCards.Count - 1) adjacentTheaters.Add(TheaterCards[sourceTheaterIndex + 1]);

            foreach (var theater in adjacentTheaters)
            {
                theater.CanPlaySelectedCard = true;
            }
        }

        private void HighlightTransportSourceCards()
        {
            ClearAbilityTargetHighlights();
            var currentPlayer = IsPlayer1Turn;
            foreach (var theater in TheaterCards)
            {
                var cardsInTheater = currentPlayer ? theater.Player1Cards : theater.Player2Cards;
                var topCard = GetUncoveredCard(cardsInTheater, currentPlayer);

                if (topCard != null && topCard != _abilitySourceCard)
                {
                    topCard.IsAbilityTarget = true;
                }
            }
        }

        private void HighlightTransportDestinationTheaters()
        {
            ClearTheaterHighlighting();
            foreach (var theater in TheaterCards)
            {
                if (theater != _abilitySourceTheater)
                {
                    theater.CanPlaySelectedCard = true;
                }
            }
        }

        private void HighlightRedeployTargets()
        {
            ClearAbilityTargetHighlights();
            var currentPlayer = IsPlayer1Turn;
            var cardCollection = currentPlayer ? (Func<TheaterCard, ObservableCollection<PlayingCard>>)(t => t.Player1Cards) : t => t.Player2Cards;

            foreach (var theater in TheaterCards)
            {
                var topCard = GetUncoveredCard(cardCollection(theater), currentPlayer);
                if (topCard != null && topCard.IsFlipped)
                {
                    topCard.IsAbilityTarget = true;
                }
            }
        }

        private void ClearTheaterHighlighting()
        {
            foreach (var theater in TheaterCards)
            {
                theater.CanPlaySelectedCard = false;
            }
        }

        private void ExecuteAbilityOnTarget(PlayingCard targetCard)
        {
            if (targetCard == null) return;

            var stateToExecute = CurrentAbilityState;

            if (stateToExecute == AbilityState.AwaitingTransportSourceCard)
            {
                _cardToMove = targetCard;
                _abilitySourceTheater = TheaterCards.First(t => t.Player1Cards.Contains(_cardToMove) || t.Player2Cards.Contains(_cardToMove));
                CurrentAbilityState = AbilityState.AwaitingTransportDestinationTheater;
                ClearAbilityTargetHighlights();
                HighlightTransportDestinationTheaters();
                return;
            }

            if (stateToExecute == AbilityState.AwaitingRedeployTarget)
            {
                var hand = IsPlayer1Turn ? Player1Cards : Player2Cards;
                var sourceTheater = TheaterCards.First(t => t.Player1Cards.Contains(targetCard) || t.Player2Cards.Contains(targetCard));

                if (IsPlayer1Turn) sourceTheater.Player1Cards.Remove(targetCard);
                else sourceTheater.Player2Cards.Remove(targetCard);
                
                targetCard.IsFlipped = false;
                hand.Add(targetCard);

                ClearAbilityTargetHighlights();
                CurrentAbilityState = AbilityState.None;
                UpdateAllStrengths();
                return;
            }

            ClearAbilityTargetHighlights();

            bool wasFaceDown = targetCard.IsFlipped;
            targetCard.FlipCard();
            
            var theater = TheaterCards.FirstOrDefault(t => t.Player1Cards.Contains(targetCard) || t.Player2Cards.Contains(targetCard));

            UpdateAllStrengths();

            switch (stateToExecute)
            {
                case AbilityState.AwaitingFlipTarget:
                    if (CheckForChain(targetCard, theater, wasFaceDown)) return;
                    EndAbility();
                    break;
                case AbilityState.AwaitingDisruptPlayer1Target:
                    if (CheckForChain(targetCard, theater, wasFaceDown)) return;

                    var currentPlayerHand = IsPlayer1Turn ? Player1Cards : Player2Cards;
                    foreach (var cardInHand in currentPlayerHand) { cardInHand.IsFlipped = true; }

                    CurrentAbilityState = AbilityState.AwaitingDisruptPlayer2Target;
                    HighlightDisruptPlayer2Targets();
        

                    if (!TheaterCards.SelectMany(t => t.Player1Cards.Concat(t.Player2Cards)).Any(c => c.IsAbilityTarget))
                    {
                        EndAbility();
                    }
                    break;
                case AbilityState.AwaitingDisruptPlayer2Target:
                    if (CheckForChain(targetCard, theater, wasFaceDown)) return;
                    EndAbility();
                    break;
            }
        }

        private void ExecuteTransportMove()
        {
            if (_cardToMove == null || SelectedTheater == null || !SelectedTheater.CanPlaySelectedCard) return;

            var sourceTheater = _abilitySourceTheater;
            var destinationTheater = SelectedTheater;
            bool isPlayer1Card = sourceTheater.Player1Cards.Contains(_cardToMove);

            if (isPlayer1Card)
            {
                sourceTheater.Player1Cards.Remove(_cardToMove);
            }
            else
            {
                sourceTheater.Player2Cards.Remove(_cardToMove);
            }

            if (isPlayer1Card)
            {
                _cardToMove.StackPosition = destinationTheater.Player1Cards.Count;
                destinationTheater.AddCard(_cardToMove, true);
            }
            else
            {
                foreach (var card in destinationTheater.Player2Cards) card.StackPosition++;
                _cardToMove.StackPosition = 0;
                destinationTheater.AddCard(_cardToMove, false);
            }

            _cardToMove = null;
            EndAbility();
        }

        private void ExecuteReinforcePlacement()
        {
            if (SelectedTheater == null || !SelectedTheater.CanPlaySelectedCard || _reinforceCard == null)
            {
                return;
            }

            var theaterToPlayIn = SelectedTheater;
            var cardToPlay = _reinforceCard;

            var currentPlayerCards = IsPlayer1Turn ? Player1Cards : Player2Cards;
            currentPlayerCards.Remove(cardToPlay);

            if (IsPlayer1Turn)
            {
                cardToPlay.StackPosition = theaterToPlayIn.Player1Cards.Count;
                theaterToPlayIn.AddCard(cardToPlay, true);
            }
            else
            {
                foreach (var card in theaterToPlayIn.Player2Cards) card.StackPosition++;
                cardToPlay.StackPosition = 0;
                theaterToPlayIn.AddCard(cardToPlay, false);
            }
            
            _reinforceCard = null;
            SelectedCard = null;
            SelectedTheater = null;
            ClearTheaterHighlighting();
            EndAbility();
        }

        private void EndAbility()
        {
            HasMadeMove = true;
            CurrentAbilityState = AbilityState.None;
            _cardToMove = null;
            _reinforceCard = null;
            ClearAbilityTargetHighlights();
            ClearTheaterHighlighting();
            UpdateAllStrengths();
            CheckBattleEnd();
        }
        
        private void UpdateAllStrengths()
        {
            _isEscalationActiveForPlayer1 = TheaterCards.SelectMany(t => t.Player1Cards).Any(c => c.Name == CardName.Escalation_S2 && !c.IsFlipped);
            _isEscalationActiveForPlayer2 = TheaterCards.SelectMany(t => t.Player2Cards).Any(c => c.Name == CardName.Escalation_S2 && !c.IsFlipped);

            var bonusP1 = TheaterCards.ToDictionary(t => t, t => 0);
            var bonusP2 = TheaterCards.ToDictionary(t => t, t => 0);

            for (int i = 0; i < TheaterCards.Count; i++)
            {
                var currentTheater = TheaterCards[i];

                foreach (var card in currentTheater.Player1Cards.Where(c => c.Name == CardName.Support_A1 && !c.IsFlipped))
                {
                    if (i > 0) bonusP1[TheaterCards[i - 1]] += 3;
                    if (i < TheaterCards.Count - 1) bonusP1[TheaterCards[i + 1]] += 3;
                }

                foreach (var card in currentTheater.Player2Cards.Where(c => c.Name == CardName.Support_A1 && !c.IsFlipped))
                {
                    if (i > 0) bonusP2[TheaterCards[i - 1]] += 3;
                    if (i < TheaterCards.Count - 1) bonusP2[TheaterCards[i + 1]] += 3;
                }
            }

            foreach (var theater in TheaterCards)
            {
                theater.Player1BonusStrength = bonusP1[theater];
                theater.Player2BonusStrength = bonusP2[theater];
            }

            foreach (var theater in TheaterCards)
            {
                theater.RecalculateStrength(true, _isEscalationActiveForPlayer1);
                theater.RecalculateStrength(false, _isEscalationActiveForPlayer2);
            }
        }

        private bool CheckForChain(PlayingCard card, TheaterCard theater, bool wasFaceDown)
        {
            var cardName = card.Name;
            bool hasChainAbility = cardName.ToString().StartsWith("Maneuver") || cardName == CardName.Ambush_L2 || cardName == CardName.Disrupt_L5 || cardName == CardName.Reinforce_L1 || cardName == CardName.Transport_S1 || cardName == CardName.Redeploy_S4;

            if (wasFaceDown && !card.IsFlipped && hasChainAbility)
            {
                if (cardName == CardName.Disrupt_L5)
                {
                    CurrentAbilityState = AbilityState.AwaitingDisruptPlayer1Target;
                }
                else if (cardName == CardName.Reinforce_L1)
                {
                    if (_mainDeck.CardsRemaining > 0)
                    {
                        _reinforceCard = _mainDeck.DrawCard();
                        _reinforceCard.IsFlipped = true;

                        var ownerHand = TheaterCards.Any(t => t.Player1Cards.Contains(card)) ? Player1Cards : Player2Cards;
                        ownerHand.Add(_reinforceCard);

                        SelectedCard = _reinforceCard;
                        CurrentAbilityState = AbilityState.AwaitingReinforceTarget;
                    }
                    else
                    {
                        return false;
                    }
                }
                else if (cardName == CardName.Redeploy_S4)
                {
                    CurrentAbilityState = AbilityState.AwaitingRedeployTarget;
                }
                else if (cardName == CardName.Transport_S1)
                {
                    HasMadeMove = true;
                    CurrentAbilityState = AbilityState.AwaitingTransportSourceCard;
                }
                else
                {
                    CurrentAbilityState = AbilityState.AwaitingFlipTarget;
                }

                EnterAbilityTargetingMode(card, theater);
                return true;
            }
            return false;
        }

        private bool CheckBlockade(PlayingCard playedCard, TheaterCard targetTheater)
        {
            var allBlockadeCards = TheaterCards
                .SelectMany(t => t.Player1Cards.Concat(t.Player2Cards))
                .Where(c => c.Name == CardName.Blockade_S5 && !c.IsFlipped)
                .ToList();

            if (!allBlockadeCards.Any()) return false;
            
            HashSet<TheaterCard> blockadeAdjacentTheaters = new HashSet<TheaterCard>();
            int targetTheaterIndex = TheaterCards.IndexOf(targetTheater);

            foreach (var blockadeCard in allBlockadeCards)
            {
                var blockadeTheater = TheaterCards.FirstOrDefault(t => t.Player1Cards.Contains(blockadeCard) || t.Player2Cards.Contains(blockadeCard));
                if (blockadeTheater != null)
                {
                    int blockadeTheaterIndex = TheaterCards.IndexOf(blockadeTheater);
                    if (blockadeTheaterIndex > 0) blockadeAdjacentTheaters.Add(TheaterCards[blockadeTheaterIndex - 1]);
                    if (blockadeTheaterIndex < TheaterCards.Count - 1) blockadeAdjacentTheaters.Add(TheaterCards[blockadeTheaterIndex + 1]);
                }
            }

            if (blockadeAdjacentTheaters.Contains(targetTheater))
            {
                int totalCardsInTheater = targetTheater.Player1Cards.Count + targetTheater.Player2Cards.Count;
                if ((totalCardsInTheater - 1) >= 3)
                {
                    if (IsPlayer1Turn)
                    {
                        targetTheater.Player1Cards.Remove(playedCard);
                    }
                    else
                    {
                        targetTheater.Player2Cards.Remove(playedCard);
                    }
                    _mainDeck.AddCardToBottom(playedCard);
                    return true;
                }
            }
            return false;
        }

        private void ClearAbilityTargetHighlights()
        {
            foreach (var card in TheaterCards.SelectMany(t => t.Player1Cards.Concat(t.Player2Cards)))
            {
                if (card.IsAbilityTarget)
                {
                    card.IsAbilityTarget = false;
                }
            }
        }


        private void ShowSurrenderConfirmation()
        {
            ShowSurrenderDialog = true;
        }

        private void ExecuteSurrender()
        {
            ShowSurrenderDialog = false;

            var surrenderingPlayerHand = IsPlayer1Turn ? Player1Cards : Player2Cards;
            int cardsInHand = surrenderingPlayerHand.Count;

            bool wasFirstPlayer = (IsPlayer1Turn && _isPlayer1FirstInBattle) || (!IsPlayer1Turn && !_isPlayer1FirstInBattle);

            if (IsPlayer1Turn)
            {
                _gameManager.Player2.Points += (short)Player.CalculateSurrenderPoints(cardsInHand, wasFirstPlayer);
            }
            else
            {
                _gameManager.Player1.Points += (short)Player.CalculateSurrenderPoints(cardsInHand, wasFirstPlayer);
            }

            OnPropertyChanged(nameof(Player1Points));
            OnPropertyChanged(nameof(Player2Points));

            if (_gameManager.Player1.Points >= 12 || _gameManager.Player2.Points >= 12)
            {
                Winner = _gameManager.Player1.Points >= 12 ? _gameManager.Player1 : _gameManager.Player2;
                IsGameOver = true;
            }
            else
            {
                StartNewBattle();
            }
        }

    }
}