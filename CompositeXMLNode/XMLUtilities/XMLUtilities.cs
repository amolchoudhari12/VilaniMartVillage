using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using Vilani.CompositeXMLNodes;
using System.Xml;
using System.Xml.Serialization;

namespace Vilani.BusinessProcessor.Core.CompositeXMLNodes.XMLUtilities
{
    public class XMLUtilities
    {
        public static string Serialize(CompositeXMLNode p)
        {
            System.Xml.Serialization.XmlSerializer x = new System.Xml.Serialization.XmlSerializer(p.GetType());
            string xml;

            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Encoding = new UnicodeEncoding(false, false); // no BOM in a .NET string
            settings.Indent = false;
            settings.OmitXmlDeclaration = false;


            using (StringWriter textWriter1 = new StringWriter())
            {
                using (XmlWriter xmlWriter = XmlWriter.Create(textWriter1, settings))
                {
                    x.Serialize(xmlWriter, p);
                }
                xml = textWriter1.ToString();
            }


            XmlSerializer serializer = new XmlSerializer(typeof(CompositeXMLNode));
            TextWriter tw = new StreamWriter("C:\\property.xml");
            serializer.Serialize(tw, p);
            tw.Close(); 


            return xml;
        }

        public static CompositeXMLNode DeserializeFromXML(string xml)
        {
            XmlSerializer ser;
            ser = new XmlSerializer(typeof(CompositeXMLNode));
            StringReader stringReader;
            stringReader = new StringReader(xml);
            XmlTextReader xmlReader;
            xmlReader = new XmlTextReader(stringReader);
            CompositeXMLNode obj;
            obj = (CompositeXMLNode)ser.Deserialize(xmlReader);
            xmlReader.Close();
            stringReader.Close();
            return obj;
        }


    }
}
