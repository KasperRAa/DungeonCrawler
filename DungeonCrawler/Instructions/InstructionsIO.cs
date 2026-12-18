using DungeonCrawler.DungeonRoomLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DungeonCrawler.Instructions
{
    internal static class InstructionsIO
    {
        private static string _instructionsAssetsPath = Path.Combine(Application.StartupPath, "Assets\\Instructions");
        private static string _npcs = Path.Combine(_instructionsAssetsPath, "NPCs");
        private static string _rooms = Path.Combine(_instructionsAssetsPath, "Rooms");

        private static JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions()
        {
            WriteIndented = true,
            IgnoreReadOnlyProperties = true
        };

        public static void SaveNPC(NPCInstructions instructions)
        {
            string data = JsonSerializer.Serialize(instructions, _jsonSerializerOptions);

            File.WriteAllText(Path.Combine(_npcs, $"{instructions.Name}.txt"), data);
        }
        public static NPCInstructions LoadNPC(string name)
        {
            return JsonSerializer.Deserialize<NPCInstructions>(File.ReadAllText(Path.Combine(_npcs, $"{name}.txt"))) ?? throw new Exception("Error in loading NPC");
        }
        public static bool NPCExists(string name) => File.Exists(Path.Combine(_npcs, $"{name}.txt"));
        public static string[] GetAllNPCs()
        {
            var files = Directory.GetFiles(_npcs);
            
            for (int i = 0; i < files.Length; i++)
            {
                files[i] = files[i].Split('\\').Last().Split('.').First();
            }

            return files.Where(file => file != "_NOTE_").ToArray();
        }

        public static void SaveRoom(RoomInstructions instructions)
        {
            string data = JsonSerializer.Serialize(instructions, _jsonSerializerOptions);

            File.WriteAllText(Path.Combine(_rooms, $"{instructions.Name}.txt"), data);
        }

        public static RoomInstructions[] GetAllRooms()
        {
            var paths = Directory.GetFiles(_rooms);

            List<RoomInstructions> instructions = new();
            foreach (var path in paths)
            {
                string data = File.ReadAllText(path);
                if (path.Split('\\').Last().Split('.').First() == "_NOTE_") continue;

                instructions.Add(JsonSerializer.Deserialize<RoomInstructions>(data, _jsonSerializerOptions) ?? throw new Exception("Error in decoding room instructions"));
            }

            return instructions.ToArray();
        }
        public static bool RoomExists(string name) => File.Exists(Path.Combine(_rooms, $"{name}.txt"));
    }
}
