using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.Instructions
{
    internal class NPCInstructions
    {
        public int HP { get; set; }
        public int Damage { get; set; }
        public string Name { get; set; }
        public NPCInstructions(int hp, int damage, string name)
        {
            HP = hp;
            Damage = damage;
            Name = name;
        }
    }
}
