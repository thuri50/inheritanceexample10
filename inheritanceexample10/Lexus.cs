class Lexus : manufacturer
{
    public string model;
    public int year;
    public Lexus()
    {
        model = "RX";
        year = 2023;
    }
    public void move()
    {
        Console.WriteLine("This is a Lexus vehicle");
    }
}