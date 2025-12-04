using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_4
{
    internal class QuestItem
    {
        public int ItemID
        {
            get; private set;
        }
        public QuestItem(int itemID)
        {
            ItemID = itemID;
        }
    }
}
