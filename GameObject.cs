public class GameObject
{
    public string Name { get; set; }
    public char DisplayChar { get; set; }
    public int X { get; set; }
    public int Y { get; set; }

    public GameObject(string name, char displayChar, int x, int y)
    {
        Name = name;
        DisplayChar = displayChar;
        X = x;
        Y = y;
    }
}
