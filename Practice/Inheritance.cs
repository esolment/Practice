using System.Reflection.Metadata;

namespace Practice;

public static class Inheritance
{
    // 1
    public class Animal
    {
        public string Name;

        public virtual void MakeSound()
        {
            Console.WriteLine("Животное издаёт звук");
        }
    }

    public class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Гав-гав");
        }
    }

    public class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Мяу-мяу");
        }
    }
    
    // 2
    public class Vehicle
    {
        public int Speed;
        public int Passengers;

        public virtual void Move()
        {
            Console.WriteLine("Транспорт движется");
        }
    }

    public class Car : Vehicle
    {
        public override void Move()
        {
            Console.WriteLine($"Машина едет со скоростью {Speed} км/ч");
        }
    }

    public class Bicycle : Vehicle
    {
        public override void Move()
        {
            Console.WriteLine($"Велосипед движется со скоростью {Speed} км/ч");
        }
    }
    
    // 3
    public class Employee(string name)
    {
        public string Name = name;

        public virtual int GetSalary()
        {
            return 0;
        }
    }

    public class Manager(string name) : Employee(name)
    {
        public override int GetSalary()
        {
            return 50000;
        }
    }

    public class Developer(string name, int hourlyRate, int hoursWorked) : Employee(name)
    {
        public int HoursWorked = hoursWorked;
        public int HourlyRate = hourlyRate;

        public override int GetSalary()
        {
            return HoursWorked * HourlyRate;
        }
    }

    public abstract class Shape
    {
        public abstract double GetArea();
    }

    public class Circle(double radius) : Shape
    {
        public double Radius { get; set; } = radius;

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    public class Rectangle(double width, double height) : Shape
    {
        public double Width { get; set; } = width;
        public double Height { get; set; } = height;

        public override double GetArea()
        {
            return Width * Height;
        }
    }
    
    public static void Run()
    {
        // 1
        Animal[] animals = [new Animal(),  new Dog(), new Cat()];
        foreach (var animal in animals)
        {
            animal.MakeSound();
            
        }
        
        // 2
        Vehicle[] vehicles = [new Vehicle(), new Car(), new Bicycle()];
        foreach (var vehicle in vehicles)
        {
            vehicle.Move();
        }
        
        // 3
        Employee[] employees = [new Employee("Who are you?"), new Manager("Manager"), new Developer("Developer", 1250, 164)];
        int salarySum = 0;
        foreach (var employee in employees)
        {
            salarySum += employee.GetSalary();
        }
        Console.WriteLine($"Компания тратит на сотрудников {salarySum}");
        
        // 4
        Shape[] shapes = [new Circle(5), new Rectangle(5, 5)];
        string shapeName = shapes[0].GetType().Name;
        double shapeArea = shapes[0].GetArea();
        for (int i = 1; i < shapes.Length; i++)
        {
            if (shapes[i].GetArea() is var newArea && newArea > shapeArea) { shapeArea = newArea; }
        }
        Console.WriteLine($"Самая большая площадь: {shapeName}, {shapeArea}");
    }
}