using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using Vilani.CompositeXMLNodes;

namespace VilaniMart.CompositeXMLNodes
{
    [XmlInclude(typeof(LeafXMLNode))]
    
    public abstract class XMLNodeComponent
    {
        [XmlElement("ID")]
        public string Key;

        [XmlElement("NodeValue")]
        public string Value;

        public XMLNodeComponent()
        {

        }
        public XMLNodeComponent(string key, string value)
        {
            this.Key = key;
            this.Value = value;
        }

        public XMLNodeComponent(string name)
        {
            this.Value = name;
        }

        public abstract void Add(XMLNodeComponent node);

        public abstract void Remove(XMLNodeComponent node);

        public abstract void Display(int id);



    }
}
