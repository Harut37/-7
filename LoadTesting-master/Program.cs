using System;
using System.Diagnostics;
using System.Net.Http;
using System.Threading.Tasks;

namespace LoadTesting
{
    class Program
    {
     
        private static readonly HttpClient client = new HttpClient();

        static void Main(string[] args)
        {
         
            MainAsync().Wait();

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

      
        static async Task MainAsync()
        {
            Console.WriteLine("🎯 Начало нагрузочного тестирования...");
            Console.WriteLine("⏱️  Отправляем 100 запросов к сайту...");

       
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start(); 

   
            Task[] tasks = new Task[100];


            for (int i = 0; i < 100; i++)
            {

                tasks[i] = SendRequestAsync(i + 1);
            }


            Console.WriteLine("🕒 Ожидаем завершения всех запросов...");
            await Task.WhenAll(tasks);


            stopwatch.Stop();

            Console.WriteLine("📊 РЕЗУЛЬТАТЫ ТЕСТИРОВАНИЯ:");
            Console.WriteLine($"⏱️  Общее время выполнения: {stopwatch.ElapsedMilliseconds} мс");
            Console.WriteLine($"📈 Среднее время выполнения: {stopwatch.ElapsedMilliseconds / 100.0} мс");

            Console.WriteLine("✅ Тестирование завершено!");
        }

        static async Task SendRequestAsync(int requestId)
        {
            try
            {

                var response = await client.GetAsync("https://www.saucedemo.com/");

                Console.WriteLine($"📡 Запрос {requestId}: Status {response.StatusCode}");
            }
            catch (Exception ex)
            {

                Console.WriteLine($"❌ Ошибка в запросе {requestId}: {ex.Message}");
            }
        }
    }
}