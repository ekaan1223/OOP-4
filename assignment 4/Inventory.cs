using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_4
{
    internal class Inventory
    {
        public void AddItem(Item newItem)
        {
            if (newItem != null)
            {
                Console.WriteLine($"Added {newItem.Name}");
            }
            else
            {
                Console.WriteLine("Cannot add null item.");
            }
        }
    }
}
