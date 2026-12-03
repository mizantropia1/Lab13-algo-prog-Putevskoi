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



// Шаг 5. Знакомство с перегрузкой методов

// class Program {
//     static void Main() {
//         Console.WriteLine(Add(2, 3));  // вызовет первый вариант: int 
//         Add(int, int) → 5
//         Console.WriteLine(Add(2.5, 3.5)); // вызовет второй вариант: 
//         double Add(double, double) → 6.0
//         Console.WriteLine(Add(2, 3, 4)); // вызовет третий вариант: 
//         int Add(int, int, int) → 9
//     }

//     static int Add(int a, int b) {
//         return a + b;
//     }

//     static double Add(double a, double b) {
//         return a + b;
//     }

//     static int Add(int a, int b, int c) {
//         return a + b + c;
//     }
// } 



Console.WriteLine();
Console.WriteLine("Задача Б.");
PrintPerson("Иван", 25);
PrintPerson("Мария", 30);
PrintPerson("Пётр", 19);

void PrintPerson(string name2, int age2) {
    Console.WriteLine($"Имя: {name2}, возраст: {age2}");
}



Console.WriteLine();
Console.WriteLine("Задача В.");
int number = 7;
if (IsEven(number)) {
    Console.WriteLine($"{number} - чётное");
} else {
    Console.WriteLine($"{number} - нечётное");
}
bool IsEven(int number)
{
    return number % 2 == 0;
}



Console.WriteLine();
Console.Write("Введите свою фамилию: "); 
string surname = Console.ReadLine()!.Trim(); 
if (string.IsNullOrEmpty(surname)) { 
Console.WriteLine("Фамилия не введена. Завершение работы."); 
return; 
} 
Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear); 
var assigned = Enumerable.Range(1, 10) 
.OrderBy(_ => rnd.Next()) 
.Take(2) 
.OrderBy(x => x) 
.ToList();
Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}"); 



Console.WriteLine();
Console.WriteLine("Вариант 6.");
int CountVowels(string word) {
    string vowels = "аеёиоуыэюяaeiouyАЕЁИОУЫЭЮЯAEIOUY";
    int count = 0;
    foreach (char letter in word) {
        if (vowels.Contains(letter)) {
            count++;
        }
    }
    return count;
}

Console.WriteLine(CountVowels("программа"));



Console.WriteLine();
Console.WriteLine("Вариант 9.");
bool ContainsValue(int[] numbers2, int target2) {
    foreach (int number2 in numbers2) {
        if (number2 == target2) {
            return true;
        }
    }
    return false;
}

int[] values2 = { 1042, 1058, 1071, 1093, 1105 };

Console.Write("Введите число: ");
int target2 = int.Parse(Console.ReadLine()!);

if (ContainsValue(values2, target2)) {
    Console.WriteLine("Найдено");
} else {
    Console.WriteLine("Не найдено");
}