using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using VilaniMart.Models;
using System.Xml.Serialization;
using System.IO;
using System.Xml;
using System.Xml.Linq;

using Vilani.CompositeXMLNodes;
using VilaniMart.Areas.Home.Models;
using VilaniMartVillage.Models;

namespace VilaniMart
{
    public static class Common
    {


        /// <summary>
        /// Serializing Local Areas
        /// </summary>
        /// <param name="medadata"></param>
        /// <param name="location"></param>
        public static void SerializeToLocalAreaData(List<LocalAreaData> medadata, string location)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<LocalAreaData>));

            TextWriter textWriter = new StreamWriter(location + Constants.LOCALAREA_DATA_FILENAME);
            serializer.Serialize(textWriter, medadata);
            textWriter.Close();

        }

        /// <summary>
        /// Deserializing Local Areas
        /// </summary>
        /// <param name="location"></param>
        /// <returns></returns>
        public static List<LocalAreaData> DeserializeLocalAreaDataFromXML(string location)
        {
            try
            {
                XmlSerializer deserializer = new XmlSerializer(typeof(List<LocalAreaData>));
                TextReader textReader = new StreamReader(location + Constants.LOCALAREA_DATA_FILENAME);
                List<LocalAreaData> localAreas;
                localAreas = (List<LocalAreaData>)deserializer.Deserialize(textReader);
                textReader.Close();

                return localAreas;
            }
            catch (DirectoryNotFoundException e)
            {
                System.IO.Directory.CreateDirectory(location);
                return new List<LocalAreaData>();
            }
            catch (FileNotFoundException e)
            {
                return new List<LocalAreaData>();
            }

        }



        /// <summary>
        /// Serializing Property Schemes
        /// </summary>
        /// <param name="medadata"></param>
        /// <param name="location"></param>
        public static void SerializeToPropertyScheme(List<RealEstateModel> medadata, string location, string fileName)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<RealEstateModel>));

            TextWriter textWriter = new StreamWriter(location + fileName);
            serializer.Serialize(textWriter, medadata);
            textWriter.Close();

        }



        /// <summary>
        /// Deserializing Property Scheme
        /// </summary>
        /// <param name="location"></param>
        /// <returns></returns>
        public static List<RealEstateModel> DeserializePropertySchemesFromXML(string location, string fileName)
        {
            try
            {
                XmlSerializer deserializer = new XmlSerializer(typeof(List<RealEstateModel>));
                TextReader textReader = new StreamReader(location + fileName);
                List<RealEstateModel> propertySchemes;
                propertySchemes = (List<RealEstateModel>)deserializer.Deserialize(textReader);
                textReader.Close();

                return propertySchemes;
            }
            catch (DirectoryNotFoundException e)
            {
                System.IO.Directory.CreateDirectory(location);
                return new List<RealEstateModel>();
            }
            catch (FileNotFoundException e)
            {
                return new List<RealEstateModel>();
            }

        }



        /// <summary>
        /// Serializing Property Schemes
        /// </summary>
        /// <param name="medadata"></param>
        /// <param name="location"></param>
        public static void SerializeToPropertySchemeComposite(List<CompositeXMLNode> medadata, string location, string fileName)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<CompositeXMLNode>));

            TextWriter textWriter = new StreamWriter(location + fileName);
            serializer.Serialize(textWriter, medadata);
            textWriter.Close();

        }


        /// <summary>
        /// Deserializing Property Scheme
        /// </summary>
        /// <param name="location"></param>
        /// <returns></returns>
        public static List<CompositeXMLNode> DeserializePropertySchemesFromXMLComposite(string location, string fileName)
        {
            try
            {
                XmlSerializer deserializer = new XmlSerializer(typeof(List<CompositeXMLNode>));
                TextReader textReader = new StreamReader(location + fileName);
                List<CompositeXMLNode> propertySchemes;
                propertySchemes = (List<CompositeXMLNode>)deserializer.Deserialize(textReader);
                textReader.Close();

                return propertySchemes;
            }
            catch (DirectoryNotFoundException e)
            {
                System.IO.Directory.CreateDirectory(location);
                return new List<CompositeXMLNode>();
            }
            catch (FileNotFoundException e)
            {
                return new List<CompositeXMLNode>();
            }

        }




        /// <summary>
        /// Serializing Requirements
        /// </summary>
        /// <param name="medadata"></param>
        /// <param name="location"></param>
        public static void SerializeToRequirement(List<RequirementModel> medadata, string location, string fileName)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<RequirementModel>));

            TextWriter textWriter = new StreamWriter(location + fileName);
            serializer.Serialize(textWriter, medadata);
            textWriter.Close();

        }



        /// <summary>
        /// Deserializing Requirements
        /// </summary>
        /// <param name="location"></param>
        /// <returns></returns>
        public static List<RequirementModel> DeserializeRequirementsFromXML(string location, string fileName)
        {
            try
            {
                XmlSerializer deserializer = new XmlSerializer(typeof(List<RequirementModel>));
                TextReader textReader = new StreamReader(location + fileName);
                List<RequirementModel> requirements;
                requirements = (List<RequirementModel>)deserializer.Deserialize(textReader);
                textReader.Close();

                return requirements;
            }
            catch (DirectoryNotFoundException e)
            {
                System.IO.Directory.CreateDirectory(location);
                return new List<RequirementModel>();
            }
            catch (FileNotFoundException e)
            {
                return new List<RequirementModel>();
            }

        }




        /// <summary>
        /// Serializing Contact Us
        /// </summary>
        /// <param name="medadata"></param>
        /// <param name="location"></param>
        public static void SerializeToContactUs(List<ContactUs> medadata, string location, string fileName)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<ContactUs>));

            TextWriter textWriter = new StreamWriter(location + fileName);
            serializer.Serialize(textWriter, medadata);
            textWriter.Close();

        }



        /// <summary>
        /// Deserializing Contact Us
        /// </summary>
        /// <param name="location"></param>
        /// <returns></returns>
        public static List<ContactUs> DeserializeContactUsFromXML(string location, string fileName)
        {
            try
            {
                XmlSerializer deserializer = new XmlSerializer(typeof(List<ContactUs>));
                TextReader textReader = new StreamReader(location + fileName);
                List<ContactUs> contactUs;
                contactUs = (List<ContactUs>)deserializer.Deserialize(textReader);
                textReader.Close();

                return contactUs;
            }
            catch (DirectoryNotFoundException e)
            {
                System.IO.Directory.CreateDirectory(location);
                return new List<ContactUs>();
            }
            catch (FileNotFoundException e)
            {
                return new List<ContactUs>();
            }

        }

    }
}