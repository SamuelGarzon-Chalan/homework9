using System;
using System.Runtime.ConstrainedExecution;

class Program
{
    static void Main(string[] args)
    {
        CarModel car = CreateCar();
        Console.WriteLine($"Car created: {car.model}");
    }

    static CarModel  CreateCar()
    {
        Console.WriteLine("Enter car model:");
        string? model = Console.ReadLine() ?? string.Empty;
        CarModel car = new CarModel(model);
        return car;
    }
}