using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Enemy goblin = new Enemy("Goblin", 50);
            Enemy orc = new Enemy("Orc", 150);
            Console.WriteLine($"Enemy 1 : {goblin.type}, Health: {goblin.health}");

            Weapon sword = new Weapon("Sword", 10, 1.2f); // float olduğu için f olmasa double olucak float yazdığın için f koyman lazım
            sword.PrintStats();

            Healer healer = new Healer();
            Console.WriteLine($"Healer can heal for: {healer.GetHealAmount()} HP");

            Player p1 = new Player("ekaan", 100);
            Player p2 = new Player("JC Denton");

            p1.TakeDamage(30);
            Console.WriteLine($"{p1.Name} Health after taking damage: {p1.Health}");

            p1.damage = 25;
            p1.Attack(goblin);
            p1.Attack(orc);
            Console.WriteLine($"{goblin.type} Health after attack: {goblin.health}");
            Console.WriteLine($"{orc.type} Health after attack: {orc.health}");

            p2.damage = 50;
            p2.Attack(goblin);
            p2.Attack(orc);
            Console.WriteLine($"{goblin.type} Health after attack: {goblin.health}");
            Console.WriteLine($"{orc.type} Health after attack: {orc.health}");

            p1.TakeDamage(1223);
            Console.WriteLine($"{p1.Name} Health after taking fatal damage: {p1.Health}");

            Potion potion = new Potion
            {
                Name = "Health Potion"

            }; // nedense ; aşşağı atıyor

            QuestItem questItem = new QuestItem(1223);
            {
                Console.WriteLine($"Quest Item ID: {questItem.ItemID}");
            }

            RectangleCollider rectCollider = new RectangleCollider
            {
                Width = 2.0f,
                Height = 3.0f
            };
            Console.WriteLine($"Rectangle Collider Area: {rectCollider.Area()}");

            Door door = new Door();
            door.Open();
            Console.WriteLine($"Is the door open? {door.IsOpen()}");
            door.Close();
            Console.WriteLine($"Is the door open? {door.IsOpen()}");

            Item swordItem = new Item
            {
                Name = "Sınged Chem-Tank",
                gold = 3000
            };  
            Console.WriteLine(swordItem);

            Inventory inventory = new Inventory();
            inventory.AddItem(swordItem);
            inventory.AddItem(null); // null ekleme denemesi

            Zombie z1 = new Zombie();
            Zombie z2 = new Zombie();   
            Zombie z3 = new Zombie();
            Console.WriteLine($"Total Zombies created: {Zombie.ZombieCount}");

            float dist = GameMath.CalculateDistance(10f, 4f);
            Console.WriteLine($"Calculated Distance: {dist}");

            GameManager.AddScore(10);
            GameManager.AddScore(20);
            Console.WriteLine($"Current Score: {GameManager.Score}");

            AudioSystem audio1 =AudioSystem.GetInstance();
            AudioSystem audio2 =AudioSystem.GetInstance();
            Console.WriteLine($"Same audio instance? {ReferenceEquals(audio1, audio2)}");
        }


        
    }
}
