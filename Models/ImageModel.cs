using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace VilaniMartVillage.Models
{
    public class ImageModel
    {

        public int PropertyID { get; set; }

        [Required]
        public HttpPostedFileWrapper CoverImage { get; set; }

        [Required]
        public HttpPostedFileWrapper Image1 { get; set; }


        public HttpPostedFileWrapper Image2 { get; set; }
        public HttpPostedFileWrapper Image3 { get; set; }
        public HttpPostedFileWrapper Image4 { get; set; }
        public HttpPostedFileWrapper Image5 { get; set; }
        public HttpPostedFileWrapper Image6 { get; set; }
        public HttpPostedFileWrapper Image7 { get; set; }
        public HttpPostedFileWrapper Image8 { get; set; }
        public HttpPostedFileWrapper Image9 { get; set; }
        public HttpPostedFileWrapper Image10 { get; set; }
    }

}
