using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Cards;

public enum CardValidity
{
    Valid,
    Expired,
    Upcoming,
    NoSubscription,
    Inactive
}
