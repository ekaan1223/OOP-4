using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_4
{
    internal class Weapon
    {
        public string name;
        public int damage;
        public float attackSpeed;

        public Weapon(string name, int damage, float attackSpeed)
        {
                       this.name = name;
            this.damage = damage;
            this.attackSpeed = attackSpeed;
        }

        public void PrintStats()
        {
            Console.WriteLine($"Weapon: {name}, Damage: {damage}, Attack Speed: {attackSpeed}");
        }

    }
}
