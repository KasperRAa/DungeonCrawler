using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.Characters
{
    internal class PC : Character
    {
        private Image _image = Images.Player;

        public override Image Image { get => _image; }
        public override int Damage => Weapon.Damage;

        public int MaxHP { get; private set; }
        public int Kills { get; private set; }
        public Weapon Weapon { get; set; }


        public PC(Point position, int maxHP) : base(position, maxHP, "Player")
        {
            MaxHP = maxHP;
            Weapon = new("Knife", 5);
        }

        public void ConfirmKill()
        {
            MaxHP++;
            Kills++;
            HP = MaxHP;
        }
    }
}
