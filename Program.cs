using System;
using System.Collections.Generic;
using System.Globalization;

namespace ResettlementRoadmap
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            // Точка входа работает с контроллером; контроллер — только с RoadmapCollection.
            RoadmapController controller = new RoadmapController();

            Console.WriteLine("==============================================");
            Console.WriteLine(" СЕРВИС ФОРМИРОВАНИЯ ДОРОЖНОЙ КАРТЫ");
            Console.WriteLine(" Постановка на учёт по программе переселения");
            Console.WriteLine("==============================================");
            Console.WriteLine();

            try
            {
                Citizenship citizenship = SelectItem(
                    "Выберите гражданство:", controller.GetCitizenship());

                Status status = SelectItem(
                    "Выберите юридический статус:", controller.GetStatus());

                Purpose purpose = SelectItem(
                    "Выберите цель прибытия:", controller.GetPurpose());

                DateTime entryDate = ReadDate(
                    "Введите дату въезда в РФ (дд.мм.гггг): ");

                DateTime arrivalDate = ReadDate(
                    "Введите дату прибытия к месту проживания (дд.мм.гггг): ");

                int familyMembersCount = ReadInt(
                    "Количество членов семьи (0 или больше): ", 0);

                string message = controller.GetMessage(
                    citizenship, status, entryDate, arrivalDate, purpose, familyMembersCount);

                Console.WriteLine();
                Console.WriteLine("=============== РЕЗУЛЬТАТ ===============");
                Console.WriteLine(message);
                Console.WriteLine("==========================================");
            }
            catch (ArgumentException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка ввода: " + ex.Message);
                Console.ResetColor();
            }

            Console.WriteLine();
            Console.WriteLine("Нажмите Enter для завершения.");
            Console.ReadLine();
        }

        private static T SelectItem<T>(string title, List<T> items)
        {
            Console.WriteLine(title);

            for (int i = 0; i < items.Count; i++)
                Console.WriteLine("{0}. {1}", i + 1, items[i]);

            while (true)
            {
                Console.Write("Ваш выбор: ");
                int selected;

                if (int.TryParse(Console.ReadLine(), out selected) &&
                    selected >= 1 && selected <= items.Count)
                {
                    Console.WriteLine();
                    return items[selected - 1];
                }

                Console.WriteLine("Введите номер от 1 до " + items.Count + ".");
            }
        }

        private static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                DateTime value;

                if (DateTime.TryParseExact(
                    Console.ReadLine(),
                    "dd.MM.yyyy",
                    CultureInfo.GetCultureInfo("ru-RU"),
                    DateTimeStyles.None,
                    out value))
                {
                    return value.Date;
                }

                Console.WriteLine("Неверный формат даты. Пример: 19.12.2026.");
            }
        }

        private static int ReadInt(string prompt, int minimum)
        {
            while (true)
            {
                Console.Write(prompt);
                int value;

                if (int.TryParse(Console.ReadLine(), out value) && value >= minimum)
                    return value;

                Console.WriteLine("Введите целое число не меньше " + minimum + ".");
            }
        }
    }
}
