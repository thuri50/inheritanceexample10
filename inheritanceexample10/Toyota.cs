class Toyota : manufacturer
{
    public string model;
    public int year;
    public Toyota()
    {
        model = "Corolla";
        year = 2021;
    }
    public void product()
    {
        Console.WriteLine("This is a Toyota vehicle");
    }
}