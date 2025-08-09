using System;


interface IMovable
{
    void Move();
}

class Car : IMovable
{
    public void Move()
    {
        Console.WriteLine("Car is moving");
    }
}

class Bicycle : IMovable
{
    public void Move()
    {
        Console.WriteLine("Bicycle is moving");
    }
}

#endregion

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Inheritance and Method Overriding ===");
        Animal genericAnimal = new Animal();
        Animal dog = new Dog();
        Animal cat = new Cat();
        genericAnimal.MakeSound();
        dog.MakeSound();
        cat.MakeSound();

        Console.WriteLine("\n=== Abstract Classes and Methods ===");
        Shape circle = new Circle(5);
        Shape rectangle = new Rectangle(4, 6);
        Console.WriteLine($"Circle Area: {circle.GetArea():F2}");
        Console.WriteLine($"Rectangle Area: {rectangle.GetArea():F2}");

        Console.WriteLine("\n=== Interfaces ===");
        IMovable car = new Car();
        IMovable bicycle = new Bicycle();
        car.Move();
        bicycle.Move();
    }
}