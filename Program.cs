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



Console.WriteLine();
Console.WriteLine("Шаг 3. Исходный код.");
double CalculateScholarship(double baseAmount, double bonusPercent) {
    return baseAmount + baseAmount * bonusPercent / 100;
}

double result = CalculateScholarship(2000, 15);
Console.WriteLine(result);



Console.WriteLine();
Console.WriteLine("Шаг 3. Выполненное задание.");
double CalculateScholarship1(double baseAmount1, double bonusPercent1) {
    return baseAmount1 + baseAmount1 * bonusPercent1 / 100;
}
bool IsEligibleForBonus1(double averageGrade1) {
    return averageGrade1 >= 4.5;
} 
double averageGrade1 = 4.8;

if (IsEligibleForBonus1(averageGrade1)) {
    double result1 = CalculateScholarship1(2000, 15);
    Console.WriteLine($"Стипендия с надбавкой: {result1}");
} else {
    double result1 = CalculateScholarship1(2000, 0);
    Console.WriteLine($"Стипендия без надбавки: {result1}");
}



Console.WriteLine();
Console.WriteLine("Шаг 4. Исходный код.");
double CalculateAverageGrade(int[] grades) {
    int sum = 0;
    foreach (int grade in grades) {
        sum += grade;
    }
    return (double)sum / grades.Length;
}
int[] grades = { 4, 5, 3, 5, 4 };
double average = CalculateAverageGrade(grades);
Console.WriteLine(average);



Console.WriteLine();
Console.WriteLine("Шаг 4. Выполненное задание.");
double CalculateAverageGrade1(int[] grades1) {
    int sum1 = 0;
    foreach (int grade1 in grades1) {
        sum1 += grade1;
    }
    return (double)sum1 / grades1.Length;
}
int CountFives1(int[] grades1){
    int count1 = 0;
    foreach (int grade1 in grades1) {
        if (grade1 == 5) {
            count1++;
        }
    }
    return count1;
}
int[] grades1 = { 4, 5, 3, 5, 4 };
double average1 = CalculateAverageGrade1(grades1);
int fivesCount1 = CountFives1(grades1);

Console.WriteLine($"Средний балл: {average1}");
Console.WriteLine($"Количество пятёрок: {fivesCount1}");