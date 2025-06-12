using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using Critters_at_War.Enums;

namespace Critters_at_War.Classes
{
    public class Deck
    {
        private Random _rng = new Random();
        public List<PlayingCard> _cards = new List<PlayingCard>();
        public Deck() 
        {
            _cards.AddRange(new[]
            {
                new PlayingCard(CardName.Support_A1, CardValue.One, CardType.Air),
                new PlayingCard(CardName.Air_Drop_A2, CardValue.Two, CardType.Air),
                new PlayingCard(CardName.Maneuver_A3, CardValue.Three, CardType.Air),
                new PlayingCard(CardName.Aerodrome_A4, CardValue.Four, CardType.Air),
                new PlayingCard(CardName.Containment_A5, CardValue.Five, CardType.Air),
                new PlayingCard(CardName.Heavy_Bombers_A6, CardValue.Six, CardType.Air),

                new PlayingCard(CardName.Reinforce_L1, CardValue.One, CardType.Ground),
                new PlayingCard(CardName.Ambush_L2, CardValue.Two, CardType.Ground),
                new PlayingCard(CardName.Maneuver_L3, CardValue.Three, CardType.Ground),
                new PlayingCard(CardName.Cover_Fire_L4, CardValue.Four, CardType.Ground),
                new PlayingCard(CardName.Disrupt_L5, CardValue.Five, CardType.Ground),
                new PlayingCard(CardName.Heavy_Tanks_L6, CardValue.Six, CardType.Ground),

                new PlayingCard(CardName.Transport_S1, CardValue.One, CardType.Sea),
                new PlayingCard(CardName.Escalation_S2, CardValue.Two, CardType.Sea),
                new PlayingCard(CardName.Maneuver_S3, CardValue.Three, CardType.Sea),
                new PlayingCard(CardName.Redeploy_S4, CardValue.Four, CardType.Sea),
                new PlayingCard(CardName.Blockade_S5, CardValue.Five, CardType.Sea),
                new PlayingCard(CardName.Super_Battleship_S6, CardValue.Six, CardType.Sea)
            });
        }

        public void Shuffle()
        {
            _cards = _cards.OrderBy(_ => _rng.Next()).ToList();
        }

        public PlayingCard DrawCard()
        {
            if (_cards.Count == 0) return null;
            PlayingCard drawnCard = _cards[0];
            _cards.RemoveAt(0);
            return drawnCard;
        }

        public void AddCardToBottom(PlayingCard card)
        {
            if (card != null)
            {
                _cards.Add(card);
            }
        }

        public int CardsRemaining => _cards.Count;
    }
}
