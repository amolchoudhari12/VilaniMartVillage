using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

namespace VilaniMartVillage.Other
{
    public class ImageProcessor
    {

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