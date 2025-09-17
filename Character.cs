public enum Identity
{
    Player,
    GM
}

public class Character
{
    public string Name { get; set; }
    public int HP { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public Identity Role { get; set; }
    public char DisplayChar { get; set; } // New: Character representation on map
    public string Description { get; set; } // New: Character description

    public Character(string name, int hp, int x, int y, Identity role, char displayChar, string description)
    {
        Name = name;
        HP = hp;
        X = x;
        Y = y;
        Role = role;
        DisplayChar = displayChar;
        Description = description;
    }
}
