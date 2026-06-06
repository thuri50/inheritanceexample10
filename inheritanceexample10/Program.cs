using System.Drawing;

manufacturer M1 = new manufacturer();
manufacturer M2 = new manufacturer("black");
M1.name = "Ibrahim auto company LTD";
M1.country = "kenya";
M1.yearEstablished = 1987;
M1. productType = "automobiles";
M1.display();
Console.WriteLine($"The {M1.brand} field is considerd the best in the world it buliding has a {M2.Colors}");
Console.WriteLine($"{M1.name} was established in the year {M1.yearEstablished} in {M1.country} dealing with{M1.productType} spare part");

Isuzu I1 = new Isuzu();
I1.model = "D-Max";
I1.year = 2020;
Isuzu I2 = new Isuzu("yellow");
I2.detail();
Console.WriteLine($"Isuzu is part of {I2.brand} field and it is{I2.Colors}");
Console.WriteLine("_______________________________");

mercedes A1 = new mercedes();
A1.model = "C-Class";
A1.year = 2022;
mercedes A2 = new mercedes();
A1.inform();
Console.WriteLine($"mercedes is part of {A2.brand} field");
Console.WriteLine($"the new mercedes that was bought in the year {A1.year} was a {A1.model}");
Console.WriteLine("************************************************");

Toyota T1 = new Toyota();
T1.model = "Corolla";
T1.year = 2021;
Toyota T2 = new Toyota();
T1.product();
Console.WriteLine($"Toyota is part of {T2.brand} field");
Console.WriteLine($"the old Toyota that was sold in the recent year {T1.year} was a {T1.model}");
Console.WriteLine("##################################################");

Lexus L1 = new Lexus();
L1.model = "RX";
L1.year = 2023;
Lexus L2 = new Lexus();
L1.move();
Console.WriteLine($"Lexus is part of {L2.brand} firld");
Console.WriteLine($"the latest Lexus that was found in china was a {L1.year} car and it was a{L1.model} model");














//parent class
class manufacturer
{
    public string name;
    public string country;
    public int yearEstablished;
    public string productType;
    public string brand;
    public string Colors;
    public manufacturer() 
    {
        brand = "automative";

    }
    public manufacturer(string color)
    {
        Colors=color;
    }
      public void display()
    {
        Console.WriteLine("This is a manufacturer");
    }
}



