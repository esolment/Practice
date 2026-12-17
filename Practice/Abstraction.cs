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

    private abstract class Transport(double speed)
    {
        public double Speed { get; set; } = speed;
        public abstract void Move();
    }

    private class Car(double speed) : Transport(speed)
    {
        public override void Move()
        {
            Console.WriteLine($"Еду по дороге со скоростью {Speed} км/ч");
        }
    }

    private class Boat(double speed) : Transport(speed)
    {
        public override void Move()
        {
            Console.WriteLine($"Плыву по воде со скоростью {Speed} км/ч");
        }
    }

    private class Plane(double speed) : Transport(speed)
    {
        public override void Move()
        {
            Console.WriteLine($"Лечу в небе со скоростью {Speed} км/ч");
        }
    }

    private abstract class BankAccount(decimal balance)
    {
        public decimal Balance { get; protected set; } = balance;
        
        public abstract void Withdraw(decimal balance);
        public abstract void Deposit(decimal balance);
    }

    private class SavingsAccount(decimal balance) : BankAccount(balance)
    {
        public override void Withdraw(decimal balance)
        {
            if (Balance - balance < 100)
            {
                throw new ArgumentOutOfRangeException(nameof(balance), "Баланс безопасного аккаунта не может быть ниже 100");
            }

            Balance -= balance;
        }

        public override void Deposit(decimal balance)
        {
            Balance += balance;
        }
    }

    private class CreditAccount(decimal balance) : BankAccount(balance)
    {
        public override void Withdraw(decimal balance)
        {
            if (Balance - balance < -500)
            {
                throw new ArgumentOutOfRangeException(nameof(balance), "Баланс кредитного аккаунта не может быть ниже -500");
            }
            
            Balance -= balance;
        }

        public override void Deposit(decimal balance)
        {
            Balance += balance;
        }
    }

    private abstract class GameCharacter(string name)
    {
        public string Name { get; } = name;
        public abstract void Attack();
    }

    private class Warrior(string name) : GameCharacter(name)
    {
        public override void Attack()
        {
            Console.WriteLine($"{Name} атакует мечом!");
        }
    }

    private class Mage(string name) : GameCharacter(name)
    {
        public override void Attack()
        {
            Console.Write($"{Name} атакует магией!");
        }
    }

    private class Archer(string name) : GameCharacter(name)
    {
        public override void Attack()
        {
            Console.WriteLine($"{Name} стреляет из лука!");
        }
    }

    private abstract class Robot(string model)
    {
        public string Model { get; } = model;
        public abstract void PerformTask();
    }

    private class CleanerRobot(string model) : Robot(model)
    {
        public override void PerformTask()
        {
            Console.WriteLine($"{Model} убирает комнату");
        }
    }
    
    private class CookRobot(string model) : Robot(model)
    {
        public override void PerformTask()
        {
            Console.WriteLine($"{Model} готовит еду");
        }
    }
    
    private class GuardRobot(string model) : Robot(model)
    {
        public override void PerformTask()
        {
            Console.WriteLine($"{Model} охраняет помещение");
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
        
        // 3
        Transport[] transports = [new Car(80), new Boat(25), new Plane(700)];
        foreach (var transport in transports)
        {
            transport.Move();
        }
        
        // 4
        
        // Безопасный аккаунт 
        SavingsAccount savingsAccount = new SavingsAccount(0m);
        savingsAccount.Deposit(200m);
        savingsAccount.Withdraw(100m);
        try
        {
            savingsAccount.Withdraw(1m);
        }
        catch (ArgumentOutOfRangeException e)
        {
            Console.WriteLine($"Успех: {e.Message}");
        }
        
        // Кредитный аккаунт
        CreditAccount creditAccount = new CreditAccount(0m);
        creditAccount.Deposit(100m);
        creditAccount.Withdraw(600);
        try
        {
            creditAccount.Withdraw(1m);
        }
        catch (ArgumentOutOfRangeException e)
        {
            Console.WriteLine($"Успех: {e.Message}");
        }
        
        // 5
        GameCharacter[] gameCharacters = [new Warrior("Warrior"), new Mage("Mage"), new Archer("Archer")];
        foreach (var gameCharacter in gameCharacters)
        {
            gameCharacter.Attack();
        }
        
        // 6
        Robot[] robots = [new CleanerRobot("CleanerRobot"), new CookRobot("CookRobot"), new GuardRobot("GuardRobot")];
        foreach (var robot in robots)
        {
            robot.PerformTask();
        }
    }
}