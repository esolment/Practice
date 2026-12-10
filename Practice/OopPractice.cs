namespace Practice;

static public class OopPractice
{
    public class Animal(string name, int age)
    {
        private string Name { get; set; } = name;
        private int Age { get; set; } = age;

        public void SetName(string name)
        {
            Name = name;
        }

        public string GetName()
        {
            return Name;
        }

        public void SetAge(int age)
        {
            Age = age;
        }

        public int GetAge()
        {
            return Age;
        }
        
        public void PringInfo()
        {
            Console.WriteLine($"{Name}, {Age}");
        }
    }

    public class Dog(string name, int age, string breed) : Animal(name, age)
    {
        public string Breed { get; } = breed;

        public void Bark()
        {
            Console.WriteLine("Гав!");
        }
    }

    public class Book(string title, string author, decimal price)
    {
        public string Title { get; } =  title;
        public string Author { get; } =  author;
        public decimal Price { get; } =  price;

        public void PrintDetails()
        {
            Console.WriteLine($"{Author} — {Title}, {Price}₽");
        }
    }

    abstract class FarmAnimal
    {
        abstract public void Eat();
        abstract public void Speak();
    }

    class Cow : FarmAnimal
    {
        public override void Eat()
        {
            Console.WriteLine("Ам-ам-ам");
        }

        public override void Speak()
        {
            Console.WriteLine("Муу");
        }
    }

    class Chicken : FarmAnimal
    {
        public override void Eat()
        {
            Console.WriteLine("Ам-ам-ам");
        }

        public override void Speak()
        {
            Console.WriteLine("Ко-ко");
        }
    }
    
    public class BankAccount(int accountNumber)
    {
        public int AccountNumber { get; } = accountNumber;
        public decimal Balance { get; private set; } = 0m;

        public void Deposit(decimal amount)
        {
            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            Balance -= amount;
        }
    }

    public class SavingsAccount(int accountNumber, decimal interestRate) : BankAccount(accountNumber)
    {
        public decimal InterestRate
        {
            get;
            set
            {
                if (value < 0m || value > 100m)
                    throw new ArgumentOutOfRangeException(nameof(value), "Процент не может быть отрицательным или больше 100");

                field = value;
            }
        } = interestRate;

        public void AddInterest(decimal interestRate)
        {
            Deposit(Balance + (Balance * (InterestRate / 100m)));
        }
    }

    public class Toy(string name, decimal price)
    {
        public string Name { get; } = name;
        public decimal Price { get; } = price;

        public virtual void Play()
        {
            Console.WriteLine("Pass");
        }
    }

    public class Car(string name, decimal price) : Toy(name, price)
    {
        public override void Play()
        {
            Console.WriteLine("Врум!");
        }
    }

    public class Doll(string name, decimal price) : Toy(name, price)
    {
        public override void Play()
        {
            Console.WriteLine("Привет, я твоя новая кукла!");
        }
    }
    
    static public void Run()
    {
        // 1
        Animal[] animals = [new Animal("1", 1), new Animal("2", 2), new Animal("3", 3), new Dog("4", 4, "Breed-4"), new Dog("5", 5, "Breed-5")];
        foreach (Animal animal in animals)
        {
            animal.PringInfo();
        }
        
        // 2
        Book[] books =
        [
            new Book("Walter White Biography", "Walter White", 100m),
            new Book("Infinite Craft", "Dream", 50m),
            new Book("Universe", "Walter Kerrigan", 5000m),
            new Book("Absolute Zero", "Steven Hokking", 506m),
            new Book("CoffeeScript", "Donald Trump", 800m)
        ];
        foreach (Book book in books)
        {
            if (book.Price > 500)
            {
                book.PrintDetails();
            } 
        }
        
        // 3
        FarmAnimal[] farmAnimals = [new Cow(), new Chicken(), new Cow(), new Cow(), new Chicken(), new Cow(), new Chicken(), new Chicken()];
        foreach (FarmAnimal animal in farmAnimals)
        {
            animal.Speak();
        }
        
        // 4
        Toy[] toys = [new Toy("Dr. Who", 999m), new Car("Hot Wheels", 599m), new Doll("Barbie", 129m)];
        foreach (Toy toy in toys)
        {
            toy.Play();
        }
    }
}