namespace Practice;

public static class Abstraction
{
    private abstract class Shape
    {
        public abstract double GetArea();
        public abstract double GetPerimeter();
    }

    private class Rectangle(double width, double height) : Shape
    {
        private double Width { get; } = width;
        private double Height { get; } = height;
        
        public override double GetArea()
        {
            return Width * Height;
        }

        public override double GetPerimeter()
        {
            return (Width + Height) * 2;
        }
    }

    private class Circle(double radius) : Shape
    {
        private double Radius { get; } = radius;

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override double GetPerimeter()
        {
            return 2 * Math.PI * Radius;
        }
    }

    private abstract class Animal(string name)
    {
        public string Name { get; } = name;

        public abstract void MakeSound();
    }

    private class Dog(string name) : Animal(name)
    {
        public override void MakeSound()
        {
            Console.WriteLine("Гав-гав");
        }
    }

    private class Cat(string name) : Animal(name)
    {
        public override void MakeSound()
        {
            Console.WriteLine("Мяу-мяу");
        }
    }

    private class Cow(string name) : Animal(name)
    {
        public override void MakeSound()
        {
            Console.WriteLine("Муу");
        }
    }
    
    public static void Run()
    {
        // 1
        Shape[] shapes = [new Rectangle(2, 3), new Circle(3), new Rectangle(3, 2), new Circle(2)];
        foreach (var shape in shapes)
        {
            Console.WriteLine(shape.GetArea());
            Console.WriteLine(shape.GetPerimeter());
        }
        
        // 2
        Animal[] animals = [new Dog("Бобик"), new Cat("Добрик"), new Cow("Борзик")];
        foreach (var animal in animals)
        {
            animal.MakeSound();
        }
    }
}