using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_4
{
    internal class Enemy
    {
        public string type;
        public int health;

        public Enemy(string type, int health)
        {
            this.type = type;
            this.health = health;
        }
    }
}
