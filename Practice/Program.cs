// 1. Переменные и арифметика
Console.WriteLine("1. Переменные и арифметика");
Practice.VariablesAndMath.Run();

// 2. Условия и операторы
Console.WriteLine("\n2. Условия и операторы");
Practice.ConditionalStatementsAndOperators.Run();

// 3. Циклы и массивы
Console.WriteLine("\n3. Циклы и массивы");
Practice.LoopsAndArrays.Run(interactive: false);

// 4. ООП
Console.WriteLine("\n4. ООП");
Practice.Oop.Run();

// 5. Конструкторы
Console.WriteLine("\n5. Конструкторы");
Practice.Constructors.Run(debug: false);
Practice.AssemblyLine.Run(interactive: false);

// 6. Наследования
Console.WriteLine("\n6. Наследования");
Practice.Inheritance.Run();
Practice.InheritLab.Run(interactive: false);

// 7. Инкапсуляция
Console.WriteLine("\n7. Инкапсуляция");
Practice.Encapsulation.Run();

// TODO: Move into 4.
Practice.OopPractice.Run();

// (C) Walter Kerrigan. All right reserved.
// Ни один ИИ не писал этот код.