// Program.cs
using Coursework.Database;
using Coursework.Logging;
using Coursework.Models;
using Microsoft.EntityFrameworkCore;

namespace Coursework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Университетская система оценок";
            
            Console.WriteLine("Запуск приложения.");
            try
            {
                using var context = ContextFactory.CreateContext();

                Console.Write("Инициализация базы данных... ");
                context.Database.Migrate();
                Console.WriteLine("База данных готова к работе.");

                var dbController = new DbController(context);

                BinaryChangeLogger? logger = null;

                try
                {
                    logger = new BinaryChangeLogger(Config.BinaryLogPath, flushIntervalMs: 5000);
                    Console.WriteLine($"Логирование в бинарный файл включено (файл: {Config.BinaryLogPath})");
                }
                catch (Exception ex)
                { Console.WriteLine($"Предупреждение: логирование в бинарный файл не работает - {ex.Message}"); }
                Console.WriteLine();

                var ui = new ConsoleUI(dbController, logger);
                ui.Run();

                Console.WriteLine("\nЗавершение работы...");
                logger?.Dispose();
                Console.WriteLine("Программа завершена.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nКРИТИЧЕСКАЯ ОШИБКА: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                Console.WriteLine("\nНажмите любую клавишу для выхода");
                Console.ReadKey();
            }
        }
    }
}
