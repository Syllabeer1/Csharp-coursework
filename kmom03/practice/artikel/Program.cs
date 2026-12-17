using System;

namespace artikel;

public class Program

{
    public static void Main(string[] args)
    {
        Engine engine = new Engine(150);
        
        Car car1 = new Car("Volvo", engine);

        Console.WriteLine(car1.GetInformation());

        Car car2 = new Car("Porsche", new Engine(300));
        
        Console.WriteLine(car2.GetInformation());




    }
}
