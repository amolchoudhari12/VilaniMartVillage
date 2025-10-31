using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace VilaniMart.Models
{

    public class LocalAreaData
    {
        [Required]
        [Range(0, Int32.MaxValue, ErrorMessage = "Invalid Number")]
        public string Key { get; set; }

        [Required]
        public string LocalAreaName { get; set; }

        [Required]
        public string FileName { get; set; }

        [Required]
        public bool IsActive { get; set; }
    }
}