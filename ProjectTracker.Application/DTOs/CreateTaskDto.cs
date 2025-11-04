using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace ProjectTracker.Application.DTOs;

public class CreateTaskDto
{
    [Required]
    public int ProjectId { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Range(0.5, 16)]
    public decimal EstimatedHours { get; set; }

    [Required]
    public string Priority { get; set; } = "Medium";

    [StringLength(100)]
    public string AssignedTo { get; set; } = "Unassigned";
}