class mercedes : manufacturer
{
    public string model;
    public int year;
    public mercedes()
    {
        model = "C-Class";
        year = 2022;
    }
    public void inform()
    {
        Console.WriteLine("This is a Mercedes vehicle");
    }
}
