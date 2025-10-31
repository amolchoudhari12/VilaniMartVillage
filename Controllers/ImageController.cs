using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VilaniMartVillage.Models;
using System.IO;
using System.Drawing.Imaging;
using System.Drawing;
using VilaniMart.Models;
using VilaniMart.Areas;
using VilaniMartVillage.Other;

namespace VilaniMartVillage.Controllers
{
    public class ImageController : BaseController
    {
        //
        // GET: /Image/

        public ActionResult Upload(int? id)
        {
            ImageModel model = new ImageModel() { PropertyID = (int)id };

            RealEstateModel propertScheme = (from s in GetPropertySchemeList() where s.PropertyID == model.PropertyID select s).FirstOrDefault();

            ViewBag.Message = propertScheme.SchemeTitle + " at " + propertScheme.LocalAreaName + " by " + propertScheme.DeveloperName;

            return View(model);
        }

        [HttpPost]
        public ActionResult Upload(ImageModel model)
        {
            if (ModelState.IsValid)
            {


                RealEstateModel propertScheme = (from s in GetPropertySchemeList() where s.PropertyID == model.PropertyID select s).FirstOrDefault();

                string imageName = (propertScheme.SchemeTitle + " " + propertScheme.LocalAreaName + " " + propertScheme.DeveloperName).ToSeoUrl();
                string folderName = (propertScheme.SchemeTitle + propertScheme.LocalAreaName).ToSeoUrl();


                var serverPath = Request.Url.AbsoluteUri.Replace(Request.Url.AbsolutePath, string.Empty) + "/Content/PropertyImages/" + folderName + "/";

                var path = Server.MapPath("..\\Content\\PropertyImages\\" + folderName);

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);


                if (model.CoverImage.ContentLength > 0)
                {
                    string fileName = imageName + "_master.jpg";
                    SaveImageToDisk(GetImage(GetImageBuffer(model.CoverImage.InputStream, model.CoverImage.InputStream.Length)), path, fileName, 70);
                    propertScheme.CoverImage = serverPath + fileName;
                }
                if (model.Image1.ContentLength > 0)
                {
                    string fileName = imageName + "_1.jpg";
                    SaveImageToDisk(GetImage(GetImageBuffer(model.Image1.InputStream, model.Image1.InputStream.Length)), path, fileName, 70);
                    propertScheme.Image1 = serverPath + fileName;
                }
                if (model.Image2 != null && model.Image2.ContentLength > 0)
                {
                    string fileName = imageName + "_2.jpg";
                    SaveImageToDisk(GetImage(GetImageBuffer(model.Image2.InputStream, model.Image2.InputStream.Length)), path, fileName, 70);
                    propertScheme.Image2 = serverPath + fileName;
                }
                if (model.Image3 != null && model.Image3.ContentLength > 0)
                {
                    string fileName = imageName + "_3.jpg";
                    SaveImageToDisk(GetImage(GetImageBuffer(model.Image3.InputStream, model.Image3.InputStream.Length)), path, fileName, 70);
                    propertScheme.Image3 = serverPath + fileName;
                }
                if (model.Image4 != null && model.Image4.ContentLength > 0)
                {
                    string fileName = imageName + "_4.jpg";
                    SaveImageToDisk(GetImage(GetImageBuffer(model.Image4.InputStream, model.Image4.InputStream.Length)), path, fileName, 70);
                    propertScheme.Image4 = serverPath + fileName;
                }
                if (model.Image5 != null && model.Image5.ContentLength > 0)
                {
                    string fileName = imageName + "_5.jpg";
                    SaveImageToDisk(GetImage(GetImageBuffer(model.Image5.InputStream, model.Image5.InputStream.Length)), path, fileName, 70);
                    propertScheme.Image5 = serverPath + fileName;
                }

                if (model.Image6 != null && model.Image6.ContentLength > 0)
                {
                    string fileName = imageName + "_6.jpg";
                    SaveImageToDisk(GetImage(GetImageBuffer(model.Image6.InputStream, model.Image6.InputStream.Length)), path, fileName, 70);
                    propertScheme.Image6 = serverPath + fileName;
                }

                if (model.Image7 != null && model.Image7.ContentLength > 0)
                {
                    string fileName = imageName + "_7.jpg";
                    SaveImageToDisk(GetImage(GetImageBuffer(model.Image7.InputStream, model.Image7.InputStream.Length)), path, fileName, 70);
                    propertScheme.Image7 = serverPath + fileName;
                }
                if (model.Image8 != null && model.Image8.ContentLength > 0)
                {
                    string fileName = imageName + "_8.jpg";
                    SaveImageToDisk(GetImage(GetImageBuffer(model.Image8.InputStream, model.Image8.InputStream.Length)), path, fileName, 70);
                    propertScheme.Image8 = serverPath + fileName;
                }
                if (model.Image9 != null && model.Image9.ContentLength > 0)
                {
                    string fileName = imageName + "_5.jpg";
                    SaveImageToDisk(GetImage(GetImageBuffer(model.Image9.InputStream, model.Image9.InputStream.Length)), path, fileName, 70);
                    propertScheme.Image9 = serverPath + fileName;
                }
                if (model.Image10 != null && model.Image10.ContentLength > 0)
                {
                    string fileName = imageName + "_10.jpg";
                    SaveImageToDisk(GetImage(GetImageBuffer(model.Image10.InputStream, model.Image10.InputStream.Length)), path, fileName, 70);
                    propertScheme.Image10 = serverPath + fileName;
                }



                UpdateProeprtyScheme(propertScheme, propertScheme.XMLFileName);

                return RedirectToAction("../ManageSchemes/AddSchemeMoreDetails/" + model.PropertyID.ToString());

            }

            ViewBag.Error = "Please upload (*) marked manadatory images ";
            return View(model);
        }


        public static byte[] GetImageBuffer(Stream inputStream, long length)
        {
            System.IO.BufferedStream bf = new BufferedStream(inputStream);
            byte[] bufferImage = new byte[length];
            bf.Read(bufferImage, 0, bufferImage.Length);
            return bufferImage;

        }


        public static Image GetImage(byte[] imageBytes)
        {
            if (imageBytes != null)
            {
                MemoryStream bipimag = new MemoryStream(imageBytes);
                Image imag = Image.FromStream(bipimag); //new Bitmap(bipimag);
                return imag;

            }
            return null;

        }

        public static void SaveImageToDisk(Image original, string imagePath, string imageName, long quality)
        {

            ImageCodecInfo jpgEncoder = null;
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();
            foreach (ImageCodecInfo codec in codecs)
            {
                if (codec.FormatID == ImageFormat.Jpeg.Guid)
                {
                    jpgEncoder = codec;
                    break;
                }
            }
            if (jpgEncoder != null)
            {
                System.Drawing.Imaging.Encoder encoder = System.Drawing.Imaging.Encoder.Quality;
                EncoderParameters encoderParameters = new EncoderParameters(1);


                EncoderParameter encoderParameter = new EncoderParameter(encoder, quality);
                encoderParameters.Param[0] = encoderParameter;

                string fileOut = Path.Combine(imagePath, imageName);
                FileStream ms = new FileStream(fileOut, FileMode.Create, FileAccess.Write);
                original.Save(ms, jpgEncoder, encoderParameters);
                ms.Flush();
                ms.Close();
            }
        }
    }
}
