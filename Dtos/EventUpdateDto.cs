using System;
using System.ComponentModel.DataAnnotations;

namespace Dtos
{
    public class EventUpdateDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 3)]
        public string Title { get; set; }

        [StringLength(2000)]
        public string Description { get; set; }

        [Required]
        public DateTime EventDate { get; set; }

        [StringLength(500)]
        public string Location { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
