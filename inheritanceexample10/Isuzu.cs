class Isuzu : manufacturer
{
    public string model;
    public int year;
    public string Colors;
    public Isuzu()
    {
        model = "D-Max";
        year = 2020;
    }
    public Isuzu(string _color)
    {
        Colors = _color;
    }
    public void detail()
    {
        Console.WriteLine("This is an Isuzu vehicle");
    }
}