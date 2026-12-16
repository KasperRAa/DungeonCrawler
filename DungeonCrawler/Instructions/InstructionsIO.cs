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
    }
}
