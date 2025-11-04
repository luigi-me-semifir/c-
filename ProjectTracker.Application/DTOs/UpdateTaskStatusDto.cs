using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace ProjectTracker.Application.DTOs;

public class UpdateTaskStatusDto
{
    [Required]
    public string Status { get; set; } = string.Empty;

    public decimal? ActualHours { get; set; }

    [StringLength(500)]
    public string BlockedReason { get; set; } = string.Empty;
}