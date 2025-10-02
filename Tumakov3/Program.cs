using System;

namespace Tumakov3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //4.1
            Console.WriteLine("Упр. 4.1");
            Console.WriteLine("Введите число от 1 до 365 -> ");
            int dayOfYear = Convert.ToInt32(Console.ReadLine());
            int[] daysInMonth = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31, 100};  
            int month = 1;  
            int day = dayOfYear;  
            // Определяем месяц и день  
            while (day > daysInMonth[month - 1])  
            {  
                day -= daysInMonth[month - 1];  
                month++;  
            }
            Console.WriteLine($"Результат: {day} {Month.GetMonthName(month)}");

            //4.2
            Console.WriteLine("\nУпр. 4.2");
            Console.WriteLine("Введите число от 1 до 365 -> ");
            int dayOfYear2 = Convert.ToInt32(Console.ReadLine());
            int[] daysInMonth2 = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31, 100 };
            int month2 = 1;
            int day2 = dayOfYear;
            // Определяем месяц и день  
            while (day2 > daysInMonth2[month2 - 1])
            {
                day2 -= daysInMonth2[month2 - 1];
                month2++;
            }
            Console.WriteLine($"Результат: {day2} {Month.GetMonthName(month2)}");
            // Проверка числа  
            if (dayOfYear2 < 1 || dayOfYear2 > 365)
            {
                Console.WriteLine("число должно быть от 1 до 365");
            }

            //4.1
            Console.WriteLine("\nДЗ 4.1");
            Console.WriteLine("Введите число от 1 до 366 -> ");
            int dayOfYear1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите год -> ");
            int year = Convert.ToInt32(Console.ReadLine());
            if (year%4!=0)
            {
                int[] daysInMonth1 = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31, 100};
                int month1 = 1;
                while (dayOfYear1 > daysInMonth1[month1 - 1])
                {
                    dayOfYear1 -= daysInMonth1[month1 - 1];
                    month1++;
                }
                Console.WriteLine($"Результат: не високосный год, {dayOfYear1} {Month.GetMonthName(month1)}");
                // Проверка числа  
                if (dayOfYear1 < 1 || dayOfYear1 > 366)
                {
                    Console.WriteLine("число должно быть от 1 до 366");
                }
            }
            else if (year%4==0)
            {
                int[] daysInMonth1 = { 31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31, 100};
                int month1 = 1;
                int day1 = dayOfYear1;
                while (day1 > daysInMonth1[month1 - 1])
                {
                    day1 -= daysInMonth1[month1 - 1];
                    month1++;
                }
                Console.WriteLine($"Результат: високосный год, {day1} {Month.GetMonthName(month1)}");
                // Проверка числа  
                if (dayOfYear1 < 1 || dayOfYear1 > 366)
                {
                    Console.WriteLine("число должно быть от 1 до 366");
                }
            }

            Console.ReadKey();

        }
    }
}
