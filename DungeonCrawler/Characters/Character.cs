using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.Characters
{
    internal abstract class Character
    {
        public Point Position { get; set; }
        public int HP { get; set; }
        public bool IsAlive { get => HP > 0; }
        public string Name { get; }

        public abstract int Damage { get; }
        public abstract Image Image { get; }

        public Character(Point position, int hp, string name)
        {
            Position = position;
            HP = hp;
            Name = name;
        }

        public void Move(Point d) => Move(d.X, d.Y);
        public void Move(int dx, int dy)
        {
            Position = new(Position.X + dx, Position.Y + dy);
        }

        public void Hurt(int damage)
        {
            HP -= damage;
        }
    }
}
