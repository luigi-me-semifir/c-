using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTracker.Domain.Enums;

public enum ProjectStatus
{
    None = 0,
    Active = 1,
    Completed = 2,
    OnHold = 3,
    Cancelled = 4
}