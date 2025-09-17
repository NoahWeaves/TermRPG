using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TTRPG_Terminal
{
    public class GameState
    {
        public List<Character> Characters { get; set; } = new List<Character>();
        public List<GameObject> GameObjects { get; set; } = new List<GameObject>();
        // Add other game state variables as needed (e.g., current map data if it becomes more complex)
    }

    public static class GameStateManager
    {
        private static string SaveFilePath = "game_state.json";

        public static void SaveGame(GameState state)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(state, options);
            File.WriteAllText(SaveFilePath, jsonString);
            Console.WriteLine($"Game saved to {SaveFilePath}");
        }

        public static GameState LoadGame()
        {
            if (!File.Exists(SaveFilePath))
            {
                Console.WriteLine("No save file found. Starting new game.");
                return new GameState();
            }

            string jsonString = File.ReadAllText(SaveFilePath);
            GameState? state = JsonSerializer.Deserialize<GameState>(jsonString);
            
            // Handle null case for state (e.g., if deserialization fails)
            if (state == null)
            {
                Console.WriteLine("Error loading game state. Starting new game.");
                return new GameState();
            }

            Console.WriteLine($"Game loaded from {SaveFilePath}");
            return state;
        }
    }
}
