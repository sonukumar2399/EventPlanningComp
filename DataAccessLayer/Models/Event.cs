using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class Event
    {
        [Key]
        public int EventId { get; set; }

        [Required,StringLength(25)]
        public string Name { get; set; }=String.Empty;

        [Required]
        public DateTime Date { get; set; }

        [Required, StringLength(50)]
        public string Type { get; set; } = string.Empty;

        [Required]
        public decimal Budget {  get; set; } 


    }
}
