using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonCrawler
{
    internal static class Images
    {
        private static string _imageAssetsPath = Path.Combine(Application.StartupPath, "Assets\\Images");
        private static string _structuresPath = Path.Combine(_imageAssetsPath, "Structures");
        private static string _charactersPath = Path.Combine(_imageAssetsPath, "Mobs");

        public static Image DoorOpen = Image.FromFile(Path.Combine(_structuresPath, "Door_Open.png"));
        public static Image DoorClosed = Image.FromFile(Path.Combine(_structuresPath, "Door_Closed.png"));
        public static Image Floor = Image.FromFile(Path.Combine(_structuresPath, "Floor.png"));
        public static Image Wall = Image.FromFile(Path.Combine(_structuresPath, "Wall.png"));
        public static Image Start = Image.FromFile(Path.Combine(_structuresPath, "Start.png"));
        public static Image End = Image.FromFile(Path.Combine(_structuresPath, "End.png"));

        public static Image Player = Image.FromFile(Path.Combine(_imageAssetsPath, "Player.png"));
        public static Image WeaponPackage = Image.FromFile(Path.Combine(_imageAssetsPath, "WeaponPackage.png"));

        public static bool ImageExistsNPC(string name)
        {
            string path = Path.Combine(_charactersPath, $"{name}.png");
            return File.Exists(path);
        }
        public static Image GetImageNPC(string name)
        {
            string path = Path.Combine(_charactersPath, $"{name}.png");
            return Image.FromFile(path);
        }

        public static void SaveImage(string name, Image image)
        {
            image.Save(Path.Combine(_charactersPath, $"{name}.png"), ImageFormat.Png);
        }
    }
}
