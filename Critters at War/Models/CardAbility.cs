using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Critters_at_War.Classes;

namespace Critters_at_War.Models
{
    public class CardAbility
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsPermanent { get; set; }
        public Action<PlayingCard, TheaterCard, Player> ExecuteAbility { get; set; }

        public CardAbility(string name, string description, bool isPermanent, Action<PlayingCard, TheaterCard, Player> executeAbility)
        {
            Name = name;
            Description = description;
            IsPermanent = isPermanent;
            ExecuteAbility = executeAbility;
        }
    }
}
