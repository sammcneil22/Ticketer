using System;
using System.ComponentModel.DataAnnotations;

namespace Ticketer.Models
{
    public class Concert
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        public string Description { get; set; }
        public string? ImagePath { get; set; }

        // New fields
        public string Genre { get; set; }
        public string Location { get; set; }
        public string Owner { get; set; }
    }
}