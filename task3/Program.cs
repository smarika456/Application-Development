// ========== Part A: Printer (Overloading) ==========
Console.WriteLine("===== Part A: Printer =====");

Printer printer = new Printer();
printer.Print("Hello World");
printer.Print(100);
printer.Print("Hi", 3);

Console.WriteLine();

// ========== Part B: Teacher (Overriding) ==========
Console.WriteLine("===== Part B: Teacher =====");

NepaliTeacher nt = new NepaliTeacher("Ram");
EnglishTeacher et = new EnglishTeacher("Sita");

Console.WriteLine("--- Nepali Teacher ---");
nt.Teaching();
nt.SalaryInfo();

Console.WriteLine();

Console.WriteLine("--- English Teacher ---");
et.Teaching();
et.SalaryInfo();