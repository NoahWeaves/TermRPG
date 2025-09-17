using System;
using System.Collections.Generic;

namespace TTRPG_Terminal
{
    public enum GameMode // Moved GameMode enum here
    {
        Playing,
        Menu,
        PlacingObject // New game mode for placing objects
    }

    public enum MenuState // New enum for menu states
    {
        MainMenu,
        CreateEntityMenu,
        ObjectManagementMenu, // New menu state for object management
        CreatingObjectNameInput, // New: for inputting object name
        CreatingObjectCharInput, // New: for inputting object display character
        EditingObjectNameInput, // New: for editing object name
        EditingObjectCharInput // New: for editing object display character
    }

    public class UIManager
    {
        private int MapWidth;
        private int MapHeight;

        public UIManager(int mapWidth, int mapHeight)
        {
            MapWidth = mapWidth;
            MapHeight = mapHeight;
        }

        public void DisplayCharacterInfo(Character? character)
        {
            int infoLine = MapHeight + 1;
            Console.SetCursorPosition(0, infoLine);
            Console.Write(new string(' ', Console.WindowWidth)); // Clear the entire line

            if (character != null)
            {
                Console.SetCursorPosition(0, infoLine);
                Console.Write($"Selected: {character.Name} (HP: {character.HP})");
            }
        }

        public void DisplayModeInfo(GameMode currentMode, bool isCursorMode)
        {
            int modeLine = MapHeight + 2;
            Console.SetCursorPosition(0, modeLine);
            Console.Write(new string(' ', Console.WindowWidth)); // Clear the entire line
            Console.SetCursorPosition(0, modeLine);

            string modeText = currentMode.ToString();
            if (currentMode == GameMode.Playing)
            {
                modeText += (isCursorMode ? " (Cursor)" : " (Player)");
            }
            else if (currentMode == GameMode.PlacingObject) // New: Display for PlacingObject mode
            {
                modeText = "Placing Object";
            }
            Console.Write($"Mode: {modeText}");
        }

        public void DisplayMenu(MenuState menuState, List<GameObject>? gameObjects = null)
        {
            // Clear a larger section for the menu to avoid artifacts from the map
            for (int y = 0; y < MapHeight + 3; y++)
            {
                Console.SetCursorPosition(0, y);
                Console.Write(new string(' ', Console.WindowWidth));
            }

            Console.SetCursorPosition(0, 0);
            Console.ForegroundColor = ConsoleColor.Cyan;

            switch (menuState)
            {
                case MenuState.MainMenu:
                    Console.WriteLine("========== MENU ==========");
                    Console.WriteLine("1. Create New Entity");
                    Console.WriteLine("2. Load Game");
                    Console.WriteLine("3. Save Game");
                    Console.WriteLine("4. Exit");
                    Console.WriteLine("==========================");
                    break;
                case MenuState.CreateEntityMenu:
                    Console.WriteLine("======== CREATE ENTITY ========");
                    Console.WriteLine("1. Character");
                    Console.WriteLine("2. Object");
                    Console.WriteLine("B. Back");
                    Console.WriteLine("===============================");
                    break;
                case MenuState.ObjectManagementMenu:
                    Console.WriteLine("======== OBJECTS ========");
                    Console.WriteLine("1. New Object");
                    
                    if (gameObjects != null && gameObjects.Count > 0)
                    {
                        Console.WriteLine("--- Existing Objects ---");
                        for (int i = 0; i < gameObjects.Count; i++)
                        {
                            Console.WriteLine($"{i + 2}. {gameObjects[i].Name} ({gameObjects[i].DisplayChar})");
                        }
                        Console.WriteLine("------------------------");
                        Console.WriteLine("E. Edit Selected Object");
                        Console.WriteLine("D. Delete Selected Object");
                        Console.WriteLine("P. Place Selected Object");
                    }
                    else
                    {
                        Console.WriteLine("No objects created yet.");
                    }
                    Console.WriteLine("B. Back");
                    Console.WriteLine("=========================");
                    break;
            }
            Console.ResetColor();
        }
    }
}
