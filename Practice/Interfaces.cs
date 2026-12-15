namespace Practice;

public static class Interfaces
{
    private interface IAnimal
    {
        public void MakeSound();
    }

    private class Dog : IAnimal
    {
        public void MakeSound()
        {
            Console.WriteLine("Woof! Woof!");
        }
    }

    private class Cat : IAnimal
    {
        public void MakeSound()
        {
            Console.WriteLine("Meow...");
        }
    }

    public static void Run()
    {
        // 1
        IAnimal[] animals = [new Dog(), new Cat()];
        foreach (var animal in animals)
        {
            animal.MakeSound();
        }
    }
}