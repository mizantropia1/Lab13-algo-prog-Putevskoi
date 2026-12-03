Console.WriteLine("Шаг 1. Исходный код.");
PrintHeader();
PrintHeader();
Console.WriteLine("Основная часть программы");
PrintFooter();

void PrintHeader() {
    Console.WriteLine("^_^");
    Console.WriteLine("Лабораторная работа №13");
    Console.WriteLine("0_0");
}

void PrintFooter()
{
    Console.WriteLine(">_<");
    Console.WriteLine("    Конец программы");
    Console.WriteLine("X_X");
}



Console.WriteLine();
Console.WriteLine("Шаг 1. Выполненное задание.");
PrintHeader1();
PrintHeader1();
Console.WriteLine("Основная часть");
PrintFooter1();

void PrintHeader1() {
    Console.WriteLine("^_^");
    Console.WriteLine("Лабораторная работа №13");
    Console.WriteLine("0_0");
    Console.WriteLine("Дата формирование отчета: 17.07.2027");
}

void PrintFooter1()
{
    Console.WriteLine(">_<");
    Console.WriteLine("    Конец программы");
    Console.WriteLine("X_X");
}



Console.WriteLine();
Console.WriteLine("Шаг 2. Исходный код.");
void PrintStudentCard(string name, int age) {
    Console.WriteLine($"Студент: {name}, возраст: {age}");
}

PrintStudentCard("Егор", 18);
PrintStudentCard("Валерия", 17);



Console.WriteLine();
Console.WriteLine("Шаг 2. Выполненное задание.");
void PrintStudentCard1(string name1, int age1, string group1) {
    Console.WriteLine($"Студент: {name1}, возраст: {age1}, группа: {group1}");
}

PrintStudentCard1("Егор", 18, "ИСП-251");
PrintStudentCard1("Валерия", 17, "ИСП-251");