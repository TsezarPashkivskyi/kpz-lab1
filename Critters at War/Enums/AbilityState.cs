using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Critters_at_War.Enums
{
    public enum AbilityState
    {
        None,
        AwaitingFlipTarget,
        AwaitingDisruptPlayer1Target,
        AwaitingDisruptPlayer2Target,
        AwaitingReinforceTarget,
        AwaitingTransportSourceCard,
        AwaitingTransportDestinationTheater,
        AwaitingRedeploySourceCard,
        AwaitingRedeployTarget
    }
}
