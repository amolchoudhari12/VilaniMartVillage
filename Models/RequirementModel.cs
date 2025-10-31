using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace VilaniMart.Areas.Home.Models
{

    public class RequirementModel
    {
        public int LocalAreaID { get; set; }

        [Required]
        public string LocalAreaName { get; set; }

        [Required]
        public string RequirementText { get; set; }

        [Required]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email address")]
        public string Email { get; set; }
        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Mobile number")]
        public string Mobile { get; set; }

        [Required]
        public string PropertyType { get; set; }

    }
}