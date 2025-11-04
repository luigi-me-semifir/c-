using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTracker.Domain.Enums;

public enum TaskStatus
{
    None = 0,
    TODO = 1,
    InProgress = 2,
    Done = 3,
    Blocked = 4
}