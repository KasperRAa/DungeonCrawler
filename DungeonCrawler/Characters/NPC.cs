using DungeonCrawler.Instructions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler.Characters
{
    internal class NPC : Character
    {
        private static Dictionary<string, Image> _images = new();

        public override int Damage { get; }
        public override Image Image { get => _images[Name]; }

        public NPC(Point position, int hp, int damage, string name) : base(position, hp, name)
        {
            Damage = damage;
        }

        public static NPC GetFromInstructions(PlacementNPC newNPC)
        {
            if (_images.ContainsKey(newNPC.Name))
            {
                if (newNPC.Name == "DefaultNPC") return DefaultNPC(newNPC.Position);
                else
                {
                    var instructions = InstructionsIO.LoadNPC(newNPC.Name);
                    return new NPC(newNPC.Position, instructions.HP, instructions.Damage, instructions.Name);
                }
            }
            else if (Images.ImageExistsNPC(newNPC.Name))
            {
                _images.Add(newNPC.Name, Images.GetImageNPC(newNPC.Name));
                return GetFromInstructions(newNPC);
            }
            else
            {
                return DefaultNPC(newNPC.Position);
            }
        }
        private static NPC DefaultNPC(Point position) => new NPC(position, 10, 4, "DefaultNPC");
    }
}
