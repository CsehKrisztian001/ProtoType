using Newtonsoft.Json;

namespace ProtoType
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Enemy enemy1 = new Enemy();
            enemy1.Name = "Ricky";
            enemy1.Health = 100;

            //referencia szerinti átadás, mindkettő azonos memória területre mutat, azonos példány
            Enemy enemy2 = enemy1;

            Console.WriteLine($"{enemy1.Health} - {enemy2.Health}");

            enemy2.Health = 150;

            Console.WriteLine($"{enemy1.Health} - {enemy2.Health}");

            Enemy enemy3 = new Enemy();
            enemy3.Name = "Romy";
            enemy3.Health = 80;

            // deepcopy jön létre, két külön példány
            Enemy enemy4 = enemy3.Clone();

            Console.WriteLine($"{enemy3.Health} - {enemy4.Health}");

            enemy4.Health = 130;

            Console.WriteLine($"{enemy3.Health} - {enemy4.Health}");
        }

        public abstract class Character<T> where T : class
        {
            public string Name { get; set; } = string.Empty;
            public int Health { get; set; }

            public T Clone()
            {
                return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(this));
            }
        }

        public class Player : Character<Player>
        {
            public List<string> Items { get; set; } = new List<string>();
        }

        public class Enemy : Character<Enemy>
        {
            public List<string> Loots { get; set; } = new List<string>();
        }
    }
}
