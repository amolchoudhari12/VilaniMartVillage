using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using VilaniMart.CompositeXMLNodes;

namespace Vilani.CompositeXMLNodes
{

    public class CompositeXMLNode : XMLNodeComponent
    {

        [XmlElement("Childrens")]
        public List<XMLNodeComponent> ListOfChilds = new List<XMLNodeComponent>();

        public CompositeXMLNode()
        {

        }
        public CompositeXMLNode(string key, string value)
            : base(key, value)
        {
            base.Key = key;
            base.Value = value;
        }

        public override void Add(XMLNodeComponent node)
        {
            ListOfChilds.Add(node);
        }

        public override void Remove(XMLNodeComponent node)
        {
            ListOfChilds.Remove(node);


        }

     


        public override void Display(int id)
        {
            Console.WriteLine("Parent is : {0} ", Value);

            foreach (var item in ListOfChilds)
            {
                Console.WriteLine("Child is : {0} ", item.Value);
            }
        }
    }
}
