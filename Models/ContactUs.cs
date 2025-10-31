using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace VilaniMartVillage.Models
{
    public class ContactUs
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }
        public string Mobile { get; set; }

        [Required]
        public string Message { get; set; }
    }
}