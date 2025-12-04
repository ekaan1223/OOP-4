using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace assignment_4
{
    internal class Player
    {
        public string Name
        {
            get; private set;
        }

        private int health;

        public int Health
        {
            get
            {
                return health;
            }
            set
            {
                if (value < 0)
                    health = 0;
                else
                    health = value;
            }
        }

        public int damage
        {
            get; set;
        }

        public Player(string name, int health)
        {
            Name = name;     
            Health = health; 
            damage = 10;
        }

        public Player(string name) : this(name, 100)
        {
        }

        public void Attack(Enemy target)
        {
            target.health -= damage;

            if (target.health < 0)
                target.health = 0;

            Console.WriteLine($"{Name} attacked {target.type} for {damage} damage.");
        }

        public void TakeDamage(int amount)
        {
            Health = Health - amount;
        }

    }

}
