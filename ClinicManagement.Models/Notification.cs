using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public int? PersonId { get; set; } 
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public string? Url { get; set; }
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsForAdmin { get; set; } = false;

        // optional navigation (only if Person class exists in Models)
        [ForeignKey(nameof(PersonId))]
        public Person? Person { get; set; }
    }
}
