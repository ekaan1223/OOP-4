using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_4
{
    internal class Item
    {
        public string Name
        {
            get; set;
        }
        public int gold 
        { 
            get; set; 
        }
        public override string ToString()
        {
            return $"Item: {Name} - Cost: {gold} gold";
        }
    }
}
