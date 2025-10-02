using dz3.Enum_dz3;
using System;
using static dz3.Enum_dz3.Enum_DaysOfWeek;

namespace dz3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            Console.WriteLine("#1"); 
            int[] numbers = new int[10];
            // Заполняем массив числами  
            Console.WriteLine("Введите 10 чисел:");
            for (int i = 0; i < 10; i++)
            {
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }
            // Проверяем упорядоченность  
            bool sorted = true;
            int position = 0;
            for (int i = 1; i < 10; i+=1)
            {
                if (numbers[i] < numbers[i - 1])
                {
                    sorted = false;
                    position = i + 1; // +1, т.к. порядковый номер  
                    break;  
                }
            }  
            if (sorted)
            {
                Console.WriteLine("Упорядочена по возрастанию");
            }
            else
            {
                Console.WriteLine($"Неупорядочена. Нарушение в числе №{position}");
            }
            

            //2
            Console.WriteLine("\n#2");
            Console.WriteLine("Введите номер карты от 6 до 14 -> ");
            int k = Convert.ToInt32(Console.ReadLine());
            string[] cards = { "6", "7", "8", "9", "10", "валет", "дама", "король", "туз" };
            if (k>5 & k < 14)
            {
                for (int i = k - 6; i < 9; i+=1)
                {
                    string card = cards[i];
                    Console.WriteLine($"{card}");
                    break;
                }
            }
            else
            {
                Console.WriteLine("Такой карты нет");
            }


            //3
            Console.WriteLine("\n#3");
            Console.WriteLine("Ввoд -> ");
            string input = Console.ReadLine();
            string output = Drinks_3.Drink(input);
            Console.WriteLine($"{output}");
            

            //4
            Console.WriteLine("\n#4");
            Console.WriteLine("Введите номер дня недели: ");
            int numDay = Convert.ToInt32(Console.ReadLine());
            dayOfWeek[] days ={dayOfWeek.Понедельник, dayOfWeek.Вторник, dayOfWeek.Среда, dayOfWeek.Четверг, dayOfWeek.Пятница, dayOfWeek.Суббота, dayOfWeek.Воскресенье};
            for(int i = 0; i<7; i++)
            {
                if(i + 1 == numDay)
                {
                    dayOfWeek theDay = days[i];
                    Console.WriteLine($"{theDay}");
                    break;
                }

            }


            //5
            Console.WriteLine("\n#5");
            string[] dolls = { "Barbie Doll", "Hello Kitty", "Batman", "Superman", "Monster High", "Hello Kitty" };
            int res = 0;
            foreach(string doll in dolls)
            {
                if(doll == "Barbie Doll" || doll == "Hello Kitty")
                {
                    res += 1;
                }
            }
            Console.WriteLine($"в сумке {res} куклы");
        }
    }
}
