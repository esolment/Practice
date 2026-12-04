namespace Practice;

public static class InheritLab
{
    public class Robot(string name)
    {
        public string Name = name;
        private int _energy = 100;

        protected void Spend()
        {
            _energy--;
        } 

        public virtual void Work()
        {
            Console.WriteLine("Двигаться");
        }
    }
    
    public class MedicRobot(string name, int kits = 10) : Robot(name)
    {
        public int Kits = kits;

        public override void Work()
        {
            base.Work();
            Console.WriteLine($"Лечить. Аптечек {Kits}");
            Spend();
        }
    }

    public class CargoRobot(string name, int capacity = 10) : Robot(name)
    {
        public int Capacity = capacity;

        public override void Work()
        {
            base.Work();
            Console.WriteLine($"Перемещать грузы. Вместимость {Capacity}");
            Spend();
        }
    }

    public class TagBase
    {
        public virtual string Tag() => "Base";
    }

    public class TagOverride : TagBase
    {
        public override string Tag() => "Override";
    }

    public class TagNew : TagBase
    {
        public new string Tag() => "New";
    }

    public class BadRobot
    {
        protected BadRobot()
        {
            Console.WriteLine(Id());
        }

        public virtual string Id() => "BadRobot";
    }

    public class BadMedic : BadRobot
    {
        private string _label = null!;

        public BadMedic(string label)
        {
            _label = label;
        }

        public override string Id() => _label.ToUpper();
    }

    public class GoodRobot
    {
        public virtual string Id() => "GoodRobot";

        public void Announce()
        {
            Console.WriteLine(Id());
        }
    }

    public class GoodMedic(string label) : GoodRobot
    {
        public override string Id() => label.ToUpper();
    }

    public class ChargeBase
    {
        public int Energy;

        public virtual void Charge(int amount)
        {
            Energy += amount;
        }
    }

    public class SolarBroken : ChargeBase
    {
        public override void Charge(int amount)
        {
            throw new NotSupportedException("Только от солнца");
        }
    }

    public interface IChargeable
    {
        void Charge(int amount);
    }

    public class PlainRobot
    {
        public int Energy;
    }

    public class BatteryRobot : PlainRobot, IChargeable
    {
        public void Charge(int amount)
        {
            Energy += amount;
        }
    }

    public class SolarRobot : PlainRobot
    {
    }

    public static class Fleet
    {
        public class Motor
        {
            public void Start()
            {
                Console.WriteLine("Мотор запущен");
            }
        }

        public abstract class Robot
        {
            public string Name;
            private int _energy = 100;
            private Motor _motor = new Motor();

            protected Robot(string name)
            {
                Name = name;
                Console.WriteLine("ctor Robot");
            }

            protected void Spend()
            {
                _energy--;
            }

            public void Move()
            {
                _motor.Start();
            }

            public abstract void Work();

            public override string ToString() => $"Robot {Name}";
        }

        public class ScoutRobot(string name) : Robot(name)
        {
            public override void Work()
            {
                Move();
                Console.WriteLine("Разведывать");
                Spend();
            }

            public override string ToString() => $"Scout {Name}";
        }

        public class CargoRobot(string name, int capacity = 10) : Robot(name)
        {
            public int Capacity = capacity;

            public override void Work()
            {
                Move();
                Console.WriteLine($"Перемещать грузы. Вместимость {Capacity}");
                Spend();
            }

            public override string ToString() => $"Cargo {Name}, вместимость {Capacity}";
        }

        public class MedicRobot : Robot
        {
            public int Kits;

            public MedicRobot(string name, int kits = 10) : base(name)
            {
                Kits = kits;
                Console.WriteLine("ctor MedicRobot");
            }

            public sealed override void Work()
            {
                Move();
                Heal();
                Spend();
            }

            protected virtual void Heal()
            {
                Console.WriteLine($"Лечить. Аптечек {Kits}");
            }

            public override string ToString() => $"Medic {Name}, аптечек {Kits}";
        }

        public class FieldMedic : MedicRobot
        {
            public FieldMedic(string name, int kits = 5) : base(name, kits)
            {
                Console.WriteLine("ctor FieldMedic");
            }

            protected override void Heal()
            {
                base.Heal();
                Console.WriteLine("Прямо на поле боя");
            }

            public override string ToString() => $"FieldMedic {Name}, аптечек {Kits}";
        }
    }
    
    public static void Run(bool interactive = false)
    {
        // 1
        Robot robot = new Robot("MR. ROBOT");
        Console.WriteLine(robot.Name);
        
        // 2
        MedicRobot medicRobot = new MedicRobot("MR. ROBOT M.D.");
        Console.WriteLine(medicRobot.Name);
        
        // 3
        Console.WriteLine(robot.GetType().GetField("Kits") is not null);
        Console.WriteLine(medicRobot.GetType().GetField("Kits") is not null);
        Console.WriteLine(medicRobot.Kits);
        
        // 4: тут нужно убрать base, но у меня его итак нет.
        
        // 5
        robot.Work();
        medicRobot.Work();
        
        // 6
        CargoRobot cargoRobot = new CargoRobot("MR. ROBOT CARGY");
        
        // 7
        Robot[] robots = [robot, medicRobot, cargoRobot];
        foreach (var r in robots)
        {
            r.Work();
        }

        // 10
        TagBase tagOverride = new TagOverride();
        TagBase tagNew = new TagNew();
        Console.WriteLine(tagOverride.Tag());
        Console.WriteLine(tagNew.Tag());

        // 11: new Fleet.Robot("x") не компилируется
        Fleet.Robot scout = new Fleet.ScoutRobot("MR. SCOUT");
        scout.Work();

        // 12: new Fleet.Robot("x") снаружи нельзя, new Fleet.MedicRobot можно
        Fleet.Robot fleetMedic = new Fleet.MedicRobot("MR. FLEET M.D.", 3);

        // 13
        foreach (var r in robots)
        {
            if (r is MedicRobot m)
            {
                Console.WriteLine(m.Kits);
            }
            else
            {
                CargoRobot? c = r as CargoRobot;
                Console.WriteLine(c is null ? "Не грузовой" : c.Capacity.ToString());
            }
        }

        // 14: Fleet.FieldMedic.Work override не компилируется (CS0239)

        // 15
        try
        {
            _ = new BadMedic("alpha");
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("NRE: _label ещё null, когда база вызвала Id()");
        }

        new GoodMedic("alpha").Announce();

        // 16
        scout.Move();

        // 17
        ChargeBase[] broken = [new ChargeBase(), new SolarBroken()];
        try
        {
            foreach (var b in broken)
            {
                b.Charge(10);
            }
        }
        catch (NotSupportedException e)
        {
            Console.WriteLine(e.Message);
        }

        PlainRobot[] plain = [new BatteryRobot(), new SolarRobot()];
        foreach (var p in plain)
        {
            if (p is IChargeable chargeable)
            {
                chargeable.Charge(10);
            }
        }
        Console.WriteLine(plain[0].Energy);

        // 18
        Fleet.Robot field = new Fleet.FieldMedic("MR. FIELD");
        field.Work();

        // 19
        Fleet.Robot[] fleetRobots = [scout, fleetMedic, new Fleet.CargoRobot("MR. CARGO"), field];
        foreach (var r in fleetRobots)
        {
            Console.WriteLine(r);
        }

        // 20
        if (interactive)
        {
            Menu();
        }
    }

    private static void Menu()
    {
        var fleet = new List<Fleet.Robot>();
        while (true)
        {
            Console.WriteLine("1 создать | 2 список | 3 миссия | 4 иерархия | 0 выход");
            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    Create(fleet);
                    break;
                case "2":
                    foreach (var r in fleet)
                    {
                        Console.WriteLine(r);
                    }
                    break;
                case "3":
                    foreach (var r in fleet)
                    {
                        r.Work();
                    }
                    break;
                case "4":
                    Report(fleet);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неизвестная команда");
                    break;
            }
        }
    }

    private static void Create(List<Fleet.Robot> fleet)
    {
        Console.WriteLine("Тип: 1 Scout | 2 Cargo | 3 Medic | 4 FieldMedic");
        string? type = Console.ReadLine()?.Trim();
        Console.Write("Имя: ");
        string name = Console.ReadLine()?.Trim() ?? "NoName";

        Fleet.Robot? created = type switch
        {
            "1" => new Fleet.ScoutRobot(name),
            "2" => new Fleet.CargoRobot(name),
            "3" => new Fleet.MedicRobot(name),
            "4" => new Fleet.FieldMedic(name),
            _ => null
        };

        if (created is null)
        {
            Console.WriteLine("Неизвестный тип");
            return;
        }

        fleet.Add(created);
        Console.WriteLine(created);
    }

    private static void Report(List<Fleet.Robot> fleet)
    {
        foreach (var group in fleet.GroupBy(r => r.GetType()))
        {
            var chain = new List<string>();
            for (Type? t = group.Key; t is not null; t = t.BaseType)
            {
                chain.Add(t.Name);
            }
            Console.WriteLine($"{string.Join(" -> ", chain)} (объектов: {group.Count()})");
        }
    }
}