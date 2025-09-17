// See https://aka.ms/new-console-template for more information
using TTRPG_Terminal;
using System.Collections.Generic; // Added for List<T>
using static TTRPG_Terminal.GameStateManager; // Added for SaveGame and LoadGame
using static TTRPG_Terminal.MenuState; // Added to access MenuState directly

// Removed GameMode enum from here - it's now in UI.cs

Console.CursorVisible = false;

const int MapWidth = 20;
const int MapHeight = 10;

// Lists to hold all characters and game objects
List<Character> characters = new List<Character>();
List<GameObject> gameObjects = new List<GameObject>();

Character player = new Character("Hero", 100, 5, 5, Identity.Player, '@', "The brave hero."); // Updated constructor
characters.Add(player);

// Initial game state loading (if a save file exists)
GameState loadedState = GameStateManager.LoadGame();
if (loadedState.Characters.Count > 0)
{
    characters = loadedState.Characters;
    gameObjects = loadedState.GameObjects;
    // Assuming player is the first character in the loaded list for simplicity
    player = characters[0];
}

Cursor gameCursor = new Cursor(0, 0);
bool isCursorMode = false;
GameMode currentGameMode = GameMode.Playing; // Initialize with Playing mode
MenuState currentMenuState = MenuState.MainMenu; // Initialize menu state
Character? selectedCharacter = null; // Nullable character for selection

// Variables for new object creation
string newObjectName = "";
char newObjectChar = ' ';

GameObject? selectedGameObject = null; // New: Selected object for placing/editing/deleting

// Variables for editing existing object
string originalObjectName = "";
char originalObjectChar = ' ';

UIManager uiManager = new UIManager(MapWidth, MapHeight);

while (true)
{
    // Clear only relevant parts of the screen based on mode
    if (currentGameMode == GameMode.Playing || currentGameMode == GameMode.PlacingObject) // Also draw map in PlacingObject mode
    {
        DrawMap();
        DrawEntities(); // Call DrawEntities to draw all characters and objects

        if (isCursorMode || currentGameMode == GameMode.PlacingObject) // Draw cursor in PlacingObject mode
        {
            // If placing object, draw the object's char at cursor, otherwise draw 'X'
            if (currentGameMode == GameMode.PlacingObject && selectedGameObject != null)
            {
                DrawEntity(selectedGameObject.DisplayChar, gameCursor.X, gameCursor.Y, ConsoleColor.Green); // Show object at cursor
            }
            else
            {
                DrawCursor(gameCursor);
            }
        }
    }
    else if (currentGameMode == GameMode.Menu) // Added to handle menu display
    {
        uiManager.DisplayMenu(currentMenuState, gameObjects); // Pass currentMenuState and gameObjects
    }

    uiManager.DisplayModeInfo(currentGameMode, isCursorMode); // Pass currentGameMode
    uiManager.DisplayCharacterInfo(selectedCharacter);

    ConsoleKeyInfo keyInfo = Console.ReadKey(true);

    if (keyInfo.Key == ConsoleKey.Escape) // Escape now cycles game modes
    {
        // Cycle through game modes
        if (currentGameMode == GameMode.PlacingObject) // If in placing object mode, escape returns to object management
        {
            currentGameMode = GameMode.Menu;
            currentMenuState = ObjectManagementMenu;
            Console.Clear();
        }
        else
        {
            currentGameMode = (GameMode)(((int)currentGameMode + 1) % Enum.GetValues(typeof(GameMode)).Length);
            Console.Clear(); // Clear the console completely when changing modes
            // Reset cursor mode if switching to a non-playing mode
            if (currentGameMode != GameMode.Playing) {
                isCursorMode = false;
                currentMenuState = MenuState.MainMenu; // Reset menu state when exiting menu mode
            }
        }
    }
    else
    {
        switch (currentGameMode)
        {
            case GameMode.Playing:
                if (keyInfo.Key == ConsoleKey.Tab) // Tab now toggles cursor mode in Playing mode
                {
                    isCursorMode = !isCursorMode;
                    selectedCharacter = null; // Deselect on mode change
                }
                else if (!isCursorMode)
                {
                    switch (keyInfo.Key)
                    {
                        case ConsoleKey.UpArrow:
                            if (player.Y > 0) player.Y--;
                            break;
                        case ConsoleKey.DownArrow:
                            if (player.Y < MapHeight - 1) player.Y++;
                            break;
                        case ConsoleKey.LeftArrow:
                            if (player.X > 0) player.X--;
                            break;
                        case ConsoleKey.RightArrow:
                            if (player.X < MapWidth - 1) player.X++;
                            break;
                        // Removed ConsoleKey.Escape here, it's now for menu toggle
                    }
                }
                else // isCursorMode
                {
                    switch (keyInfo.Key)
                    {
                        case ConsoleKey.UpArrow:
                            if (gameCursor.Y > 0) gameCursor.Y--;
                            break;
                        case ConsoleKey.DownArrow:
                            if (gameCursor.Y < MapHeight - 1) gameCursor.Y++;
                            break;
                        case ConsoleKey.LeftArrow:
                            if (gameCursor.X > 0) gameCursor.X--;
                            break;
                        case ConsoleKey.RightArrow:
                            if (gameCursor.X < MapWidth - 1) gameCursor.X++;
                            break;
                        case ConsoleKey.Enter: // Enter now selects character
                            // Simple selection logic: if cursor is on player, select player
                            selectedCharacter = null; // Reset selection
                            foreach (var charItem in characters)
                            {
                                if (gameCursor.X == charItem.X && gameCursor.Y == charItem.Y)
                                {
                                    selectedCharacter = charItem;
                                    break;
                                }
                            }
                            // Check for GameObjects at cursor position
                            // For now, only characters can be selected directly on the map
                            break;
                        case ConsoleKey.Spacebar:
                            // Simple selection logic: if cursor is on player, select player
                            // Now iterate through all characters and objects to select
                            selectedCharacter = null; // Reset selection
                            foreach (var charItem in characters)
                            {
                                if (gameCursor.X == charItem.X && gameCursor.Y == charItem.Y)
                                {
                                    selectedCharacter = charItem;
                                    break;
                                }
                            }
                            // We can add GameObject selection later
                            break;
                        // Removed ConsoleKey.Escape from here, it's now for menu toggle
                    }
                }
                break;

            case GameMode.Menu:
                switch (currentMenuState)
                {
                    case MenuState.MainMenu:
                        if (keyInfo.KeyChar == '1') // Select "Create New Entity"
                        {
                            currentMenuState = CreateEntityMenu;
                            Console.Clear(); // Clear for sub-menu
                        }
                        else if (keyInfo.KeyChar == '2') // Load Game
                        {
                            GameState loadedGameState = LoadGame();
                            characters = loadedGameState.Characters;
                            gameObjects = loadedGameState.GameObjects;

                            // Update player reference if it was modified (e.g., loaded from save)
                            if (characters.Count > 0) 
                            {
                                player = characters[0]; 
                            }

                            Console.Clear();
                            currentGameMode = GameMode.Playing; // Return to playing mode
                        }
                        else if (keyInfo.KeyChar == '3') // Save Game
                        {
                            GameState currentGameState = new GameState
                            {
                                Characters = characters,
                                GameObjects = gameObjects
                            };
                            SaveGame(currentGameState);
                            Console.Clear();
                            currentGameMode = GameMode.Playing; // Return to playing mode
                        }
                        else if (keyInfo.KeyChar == '4') // Exit
                        {
                            return; // Exit the application
                        }
                        break;
                    case MenuState.CreateEntityMenu:
                        if (keyInfo.KeyChar == '1') // Create Character
                        {
                            // Logic to create a character (placeholder for now)
                            Console.Clear();
                            Console.SetCursorPosition(0,0);
                            Console.WriteLine("Creating Character...");
                            currentMenuState = MainMenu;
                            Console.Clear();
                        }
                        else if (keyInfo.KeyChar == '2') // Object Management Menu
                        {
                            currentMenuState = ObjectManagementMenu;
                            Console.Clear();
                        }
                        else if (keyInfo.KeyChar == 'B' || keyInfo.KeyChar == 'b') // Go back
                        {
                            currentMenuState = MainMenu;
                            Console.Clear(); // Clear for main menu
                        }
                        break;
                    case MenuState.ObjectManagementMenu:
                        if (keyInfo.KeyChar == '1') // New Object
                        {
                            // Create a new default object
                            GameObject newDefaultObject = new GameObject("Unnamed Object", '?', 0, 0);
                            gameObjects.Add(newDefaultObject);
                            selectedGameObject = newDefaultObject; // Automatically select the new object

                            // Prepare for editing the new object
                            originalObjectName = selectedGameObject.Name;
                            originalObjectChar = selectedGameObject.DisplayChar;
                            newObjectName = selectedGameObject.Name; // Pre-populate with default name
                            newObjectChar = selectedGameObject.DisplayChar; // Pre-populate with default char

                            currentMenuState = EditingObjectNameInput; // Go straight to editing name
                            Console.Clear();
                        }
                        else if (char.IsDigit(keyInfo.KeyChar))
                        {
                            int objectIndex = int.Parse(keyInfo.KeyChar.ToString()) - 2; // -2 because 1 is New Object, 2 is first existing
                            if (objectIndex >= 0 && objectIndex < gameObjects.Count)
                            {
                                selectedGameObject = gameObjects[objectIndex];
                                // Display selected object info temporarily
                                Console.SetCursorPosition(0, MapHeight + 1);
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.Write($"Selected object: {selectedGameObject.Name} ({selectedGameObject.DisplayChar})");
                                Console.ResetColor();
                            }
                        }
                        else if (keyInfo.KeyChar == 'E' || keyInfo.KeyChar == 'e') // Edit Selected Object
                        {
                            if (selectedGameObject != null)
                            {
                                originalObjectName = selectedGameObject.Name;
                                originalObjectChar = selectedGameObject.DisplayChar;
                                newObjectName = selectedGameObject.Name; // Pre-populate with current name
                                newObjectChar = selectedGameObject.DisplayChar; // Pre-populate with current char
                                currentMenuState = EditingObjectNameInput;
                                Console.Clear();
                            }
                            else
                            {
                                Console.SetCursorPosition(0, MapHeight + 1);
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write("Please select an object to edit first. Press any key to continue.");
                                Console.ReadKey(true);
                                Console.ResetColor();
                                Console.Clear();
                            }
                        }
                        else if (keyInfo.KeyChar == 'D' || keyInfo.KeyChar == 'd') // Delete Selected Object
                        {
                            if (selectedGameObject != null)
                            {
                                Console.SetCursorPosition(0, MapHeight + 1);
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write($"Deleting object: {selectedGameObject.Name}. Press Y to confirm, any other key to cancel.");
                                ConsoleKeyInfo confirmKey = Console.ReadKey(true);
                                if (confirmKey.Key == ConsoleKey.Y)
                                {
                                    gameObjects.Remove(selectedGameObject);
                                    selectedGameObject = null; // Deselect after deleting
                                    Console.Clear();
                                    Console.SetCursorPosition(0, MapHeight + 1);
                                    Console.ForegroundColor = ConsoleColor.Green;
                                    Console.Write("Object deleted successfully!");
                                    Console.ResetColor();
                                    Console.ReadKey(true);
                                    Console.Clear();
                                }
                                else
                                {
                                    Console.Clear();
                                }
                            }
                            else
                            {
                                Console.SetCursorPosition(0, MapHeight + 1);
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write("Please select an object to delete first. Press any key to continue.");
                                Console.ReadKey(true);
                                Console.ResetColor();
                                Console.Clear();
                            }
                        }
                        else if (keyInfo.KeyChar == 'P' || keyInfo.KeyChar == 'p') // Place Object
                        {
                            if (selectedGameObject != null)
                            {
                                currentGameMode = (GameMode)Enum.Parse(typeof(GameMode), "PlacingObject"); // Transition to placing mode
                                isCursorMode = true; // Ensure cursor is visible
                                Console.Clear();
                            }
                            else
                            {
                                Console.SetCursorPosition(0, MapHeight + 1);
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write("Please select an object to place first. Press any key to continue.");
                                Console.ReadKey(true);
                                Console.ResetColor();
                                Console.Clear();
                            }
                        }
                        else if (keyInfo.KeyChar == 'B' || keyInfo.KeyChar == 'b') // Back
                        {
                            currentMenuState = CreateEntityMenu;
                            selectedGameObject = null; // Deselect object on back
                            Console.Clear();
                        }
                        break;
                    case MenuState.CreatingObjectNameInput:
                        // Handle name input (now also used for editing)
                        if (keyInfo.Key == ConsoleKey.Enter)
                        {
                            if (!string.IsNullOrWhiteSpace(newObjectName))
                            {
                                // Apply change if editing, otherwise it's a new object's name
                                if (selectedGameObject != null) selectedGameObject.Name = newObjectName;
                                Console.Clear();
                                currentMenuState = EditingObjectCharInput;
                            }
                            else
                            {
                                // Display error or prompt again
                                Console.SetCursorPosition(0, MapHeight + 1);
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write("Name cannot be empty. Press any key to retry.");
                                Console.ReadKey(true);
                                Console.ResetColor();
                                Console.Clear();
                            }
                        }
                        else if (keyInfo.Key == ConsoleKey.Backspace && newObjectName.Length > 0)
                        {
                            newObjectName = newObjectName.Remove(newObjectName.Length - 1);
                        }
                        else if (keyInfo.Key == ConsoleKey.B || keyInfo.Key == ConsoleKey.Escape) // Back/Cancel during editing
                        {
                            // Revert to original name if editing an existing object
                            if (selectedGameObject != null) selectedGameObject.Name = originalObjectName;
                            currentMenuState = ObjectManagementMenu;
                            Console.Clear();
                        }
                        else if (char.IsLetterOrDigit(keyInfo.KeyChar) || char.IsWhiteSpace(keyInfo.KeyChar))
                        {
                            newObjectName += keyInfo.KeyChar;
                        }
                        // Always redraw the input prompt during typing
                        Console.SetCursorPosition(0, 0);
                        Console.Clear(); // Clear before re-drawing input
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine((selectedGameObject == null || currentMenuState == CreatingObjectNameInput) ? "Enter new object name (press Enter to confirm, B to cancel):" : $"Editing {originalObjectName} name (press Enter to confirm, B to cancel):");
                        Console.WriteLine($"> {newObjectName}");
                        Console.ResetColor();
                        break;
                    case MenuState.CreatingObjectCharInput:
                        // Handle display character input (now also used for editing)
                        if (keyInfo.Key == ConsoleKey.Enter)
                        {
                            if (newObjectChar != ' ')
                            {
                                // Apply change if editing, otherwise it's a new object's char
                                if (selectedGameObject != null) selectedGameObject.DisplayChar = newObjectChar;
                                
                                Console.Clear();
                                Console.SetCursorPosition(0,0);
                                Console.WriteLine($"Object '{selectedGameObject?.Name}' ({selectedGameObject?.DisplayChar}) updated!");
                                currentMenuState = ObjectManagementMenu; // Go back to object management
                                Console.Clear();
                            }
                            else
                            {
                                // Display error or prompt again
                                Console.SetCursorPosition(0, MapHeight + 1);
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write("Display character cannot be empty. Press any key to retry.");
                                Console.ReadKey(true);
                                Console.ResetColor();
                                Console.Clear();
                            }
                        }
                        else if (keyInfo.Key == ConsoleKey.Backspace && newObjectChar != ' ')
                        {
                            newObjectChar = ' '; // Clear the character
                        }
                        else if (keyInfo.Key == ConsoleKey.B || keyInfo.Key == ConsoleKey.Escape) // Back/Cancel during editing
                        {
                            // Revert to original char if editing an existing object
                            if (selectedGameObject != null) selectedGameObject.DisplayChar = originalObjectChar;
                            currentMenuState = ObjectManagementMenu;
                            Console.Clear();
                        }
                        else if (keyInfo.KeyChar != '\0') // Accept any single character input
                        {
                            newObjectChar = keyInfo.KeyChar;
                        }
                        // Always redraw the input prompt during typing
                        Console.SetCursorPosition(0, 0);
                        Console.Clear(); // Clear before re-drawing input
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine((selectedGameObject == null || currentMenuState == CreatingObjectCharInput) ? "Enter new object display character (press Enter to confirm, B to cancel):" : $"Editing {selectedGameObject?.Name} display character (press Enter to confirm, B to cancel):");
                        Console.WriteLine($"> {(newObjectChar != ' ' ? newObjectChar.ToString() : "")}");
                        Console.ResetColor();
                        break;
                }
                break;
            case GameMode.PlacingObject: // New case for placing object mode
                // Handle cursor movement and object placement
                switch (keyInfo.Key)
                {
                    case ConsoleKey.UpArrow:
                        if (gameCursor.Y > 0) gameCursor.Y--;
                        break;
                    case ConsoleKey.DownArrow:
                        if (gameCursor.Y < MapHeight - 1) gameCursor.Y++;
                        break;
                    case ConsoleKey.LeftArrow:
                        if (gameCursor.X > 0) gameCursor.X--;
                        break;
                    case ConsoleKey.RightArrow:
                        if (gameCursor.X < MapWidth - 1) gameCursor.X++;
                        break;
                    case ConsoleKey.Enter: // Place object
                    case ConsoleKey.Spacebar: // Also place object
                        if (selectedGameObject != null)
                        {
                            // Create a new instance of the selected object at the cursor's position
                            gameObjects.Add(new GameObject(selectedGameObject.Name, selectedGameObject.DisplayChar, gameCursor.X, gameCursor.Y));
                            Console.Clear(); // Redraw map with new object
                        }
                        break;
                    // Escape to exit PlacingObject mode is handled by the main Escape check at the top of the loop
                }
                break;
        }
    }
}

void DrawMap()
{
    for (int y = 0; y < MapHeight; y++)
    {
        Console.SetCursorPosition(0, y);
        for (int x = 0; x < MapWidth; x++)
        {
            Console.Write($". ");
        }
    }
}

// Renamed to DrawEntity to be more generic
void DrawEntity(char displayChar, int x, int y, ConsoleColor color = ConsoleColor.White)
{
    Console.SetCursorPosition(x * 2, y);
    Console.ForegroundColor = color;
    Console.Write(displayChar);
    Console.ResetColor();
}

// New method to draw all entities
void DrawEntities()
{
    foreach (var character in characters)
    {
        DrawEntity(character.DisplayChar, character.X, character.Y);
    }
    foreach (var gameObject in gameObjects)
    {
        DrawEntity(gameObject.DisplayChar, gameObject.X, gameObject.Y);
    }
}

void DrawCursor(Cursor cursor)
{
    Console.SetCursorPosition(cursor.X * 2, cursor.Y);
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("X");
    Console.ResetColor();
}

