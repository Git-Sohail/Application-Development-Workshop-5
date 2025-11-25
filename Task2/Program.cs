using System;

class Program
{
    static void Main(string[] args)
    {
        // Car Object
        Car car = new Car();
        car.Brand = "Toyota";
        car.Speed = 120;
        car.Seats = 5;

        // Motorcycle Object
        Motorcycle bike = new Motorcycle();
        bike.Brand = "Yamaha";
        bike.Speed = 80;
        bike.HasCarrier = true;

        Console.WriteLine("==== Car Details ====");
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine("\n==== Motorcycle Details ====");
        bike.Start();
        bike.DisplayInfo();
        bike.Stop();
    }
}
