namespace Practice;

public static class Encapsulation
{
    public class PiggyBank(decimal goal)
    {
        public decimal Goal { get; set; } = goal > 0 ? goal : throw new ArgumentOutOfRangeException(nameof(goal), "Goal must be greater than 0");
        public decimal Balance { get; private set; } = 0m;
        public bool Broken { get; private set; } = false;

        public void Add(decimal amount)
        {
            if (Broken) { throw new InvalidOperationException("Piggy bank is already broken."); }
            if (Balance >= Goal) { throw new InvalidOperationException("Piggy bank goal is already reached."); }
            if (amount <= 0) { throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than 0"); }

            Balance += amount;
        }

        public decimal Break()
        {
            if (Broken) { throw new InvalidOperationException("Piggy bank is already broken."); }
            if (Balance < Goal) { throw new InvalidOperationException("Piggy bank goal is not reached."); }
            
            decimal result = Balance;
            Balance = 0m;
            Broken = true;
            return result;
        }
    }
    
    public static void Run()
    {
        // 1
        PiggyBank piggyBank = new PiggyBank(100m);
        piggyBank.Add(50m);
        try
        {
            piggyBank.Break();
        } 
        catch (InvalidOperationException e)
        {
            Console.WriteLine($"Успех: не удалось разбить копилку не добрав цель: {e.Message}");
        }
        piggyBank.Add(50m);
        piggyBank.Break();
        try
        {
            piggyBank.Add(10m);
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine($"Успех: не удалось добавить сумму на разбитую копилку: {e.Message}");
        }
    }
}