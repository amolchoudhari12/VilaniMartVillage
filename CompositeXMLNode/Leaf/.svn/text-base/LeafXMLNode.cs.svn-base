using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using VilaniMart.CompositeXMLNodes;

namespace Vilani.CompositeXMLNodes
{
   
    public class LeafXMLNode : XMLNodeComponent
    {
        public LeafXMLNode()
        {

        }
        public LeafXMLNode(string key, string value)
            : base(key, value)
        {
            base.Key = key;
            base.Value = value;
        }

        public LeafXMLNode(string name)
            : base(name)
        {

            base.Value = name;
        }
        public override void Add(XMLNodeComponent node)
        {
            Console.WriteLine("Can not add to leaf node");
        }

        public override void Remove(XMLNodeComponent node)
        {
            Console.WriteLine("Can not remove from leaf node");
        }

        public override void Display(int id)
        {
            Console.WriteLine("Current node is : {0}", Value);
        }
    }
}
