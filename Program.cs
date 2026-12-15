﻿// int lessonNumber = 5;

// while (lessonNumber >= 1) {
//     Console.WriteLine($"Пара {lessonNumber}");
//     lessonNumber--;
// }

// Console.WriteLine("Пары закончились");

// Console.WriteLine("Вводите оценки по одной, для завершения введите -1:");
// int grade = int.Parse(Console.ReadLine());
// int count = 0;

// while (grade != -1) {
//     Console.WriteLine($"Оценка принята: {grade}");
//     grade = int.Parse(Console.ReadLine());
//     count++;
// }

// Console.WriteLine("Ввод завершён");
// Console.WriteLine($"Количество введенных оценок: {count}");


// int sum = 0;
// int count = 0;
// int max = 0;

// Console.WriteLine("Вводите оценки, для завершения введите -1:");
// int grade = int.Parse(Console.ReadLine());

// while (grade != -1) {
//     sum += grade;
//     count++;
//     if(grade > max)
//     {
//         max = grade;
//     }
//     grade = int.Parse(Console.ReadLine());
// }

// if (count > 0)
// {
//     Console.WriteLine($"Средний балл: {(double)sum / count}");
//     Console.WriteLine($"Наибольшая оценка: {max}");
// }
// else
// {
//     Console.WriteLine("Оценок не было введено");
// }


// string correctPassword = "qwerty123";
// int count = 0;
// while (true)
// {
//     Console.Write("Введите пароль от личного кабинета: ");
//     string password = Console.ReadLine();

//     if (password == correctPassword)
//     {
//         Console.WriteLine("Доступ разрешён");
//         break;
//     }
//     count++;
//     Console.WriteLine("Неверный пароль, попробуйте снова");
// }

// Console.WriteLine($"Количество неудачных попыток: {count}");


// string answer;

// do
// {
//     Console.WriteLine("Введите дату посещения (например, 01.09): ");
//     string date = Console.ReadLine();
//     Console.WriteLine("Запись добавлена: {date}");

//     Console.WriteLine("Добавить еще одну запись?(да/нет): ");
//     answer = Console.ReadLine();
// } while (answer == "да");

// Console.WriteLine("Дневник сохранен");

// Задание А

// using System.Diagnostics;
// using System.Runtime.InteropServices;

// int N = 5;
// int multiplication = 1;

// while (multiplication <= 10)
// {
//     Console.WriteLine($"{N} * {multiplication} = {N * multiplication}");
//     multiplication++;
// }

//Задача Г

// while (true)
// {
//     Console.Write("Введите целое число: ");
//     int num = int.Parse(Console.ReadLine());
//     if (num % 7 == 0)
//     {
//         Console.WriteLine("Найдено!");
//         break;
//     }
// }

//Вариант 5

// using System.ComponentModel.DataAnnotations;
// using System.Net.NetworkInformation;

// string correct = "1234";

// while (true)
// {
//     Console.Write("Введите код домофона: ");
//     string code = Console.ReadLine();

//     if (code == correct)
//     {
//         Console.WriteLine("Дверь открыта");
//         break;
//     }

//     Console.WriteLine("Дверь закрыта");
// }

// Вариант 10

int garde;
int count = 0;

Console.WriteLine("Введите оценки (введите -1 для завершения): ");
garde = int.Parse(Console.ReadLine());

while (garde != -1)
{
    if (garde == 5)
    {
        count++;
    }
    garde = int.Parse(Console.ReadLine());
}
Console.WriteLine($"Количество оценок равным 5: {count}");