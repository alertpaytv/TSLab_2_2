using System;
using TSLab.Utils;
using TSLab.DataSource;
using TVindicators.Indicators;

namespace TSLab.Tests
{
    /// <summary>
    /// Тесты для проверки корректности реализации RMA
    /// Tests to verify RMA implementation correctness
    /// </summary>
    public static class TaRmaTests
    {
        /// <summary>
        /// Базовый тест RMA
        /// Basic RMA test
        /// </summary>
        public static void BasicRmaTest()
        {
            Console.WriteLine("=== Базовый тест RMA (Basic RMA Test) ===");
            
            // Создаем тестовые данные
            var source = new DoubleDataSeries();
            source.Add(1.0);
            source.Add(2.0);
            source.Add(3.0);
            source.Add(4.0);
            source.Add(5.0);
            
            // Создаем RMA с периодом 3
            var rma = new TaRma(source, 3);
            
            Console.WriteLine($"RMA(3) для данных [1,2,3,4,5]:");
            for (int i = 0; i < rma.Count; i++)
            {
                double value = rma[i];
                Console.WriteLine($"Бар {i}: {value:F6} ({(double.IsNaN(value) ? "NaN" : "OK")})");
            }
            
            Console.WriteLine();
        }

        /// <summary>
        /// Тест с NaN значениями
        /// Test with NaN values
        /// </summary>
        public static void RmaWithNaNTest()
        {
            Console.WriteLine("=== Тест RMA с NaN значениями (RMA with NaN Values Test) ===");
            
            var source = new DoubleDataSeries();
            source.Add(1.0);
            source.Add(2.0);
            source.Add(double.NaN);  // Пропущенное значение
            source.Add(4.0);
            source.Add(5.0);
            
            var rma = new TaRma(source, 3);
            
            Console.WriteLine($"RMA(3) для данных [1,2,NaN,4,5]:");
            for (int i = 0; i < rma.Count; i++)
            {
                double value = rma[i];
                Console.WriteLine($"Бар {i}: {value:F6} ({(double.IsNaN(value) ? "NaN" : "OK")})");
            }
            
            Console.WriteLine();
        }

        /// <summary>
        /// Тест расширений
        /// Extension methods test
        /// </summary>
        public static void ExtensionMethodsTest()
        {
            Console.WriteLine("=== Тест расширений (Extension Methods Test) ===");
            
            var source = new DoubleDataSeries();
            for (int i = 1; i <= 10; i++)
            {
                source.Add(i * 1.0);
            }
            
            var rma = source.Rma(4);
            Console.WriteLine($"Последнее значение RMA(4): {rma.GetLastValue():F6}");
            
            var values = rma.GetValues(2, 5);
            Console.WriteLine($"Значения RMA(4) для баров 2-5: [{string.Join(", ", values.Select(v => v.ToString("F6")))}]");
            
            Console.WriteLine($"Имя индикатора: {rma.Name}");
            Console.WriteLine($"Период: {rma.Length}");
            Console.WriteLine($"Количество элементов: {rma.Count}");
            
            Console.WriteLine();
        }

        /// <summary>
        /// Тест валидации
        /// Validation test
        /// </summary>
        public static void ValidationTest()
        {
            Console.WriteLine("=== Тест валидации (Validation Test) ===");
            
            try
            {
                new TaRma(null, 3);
                Console.WriteLine("ERROR: Должно было быть исключение для null source");
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"OK: Перехвачено исключение для null source: {ex.Message}");
            }
            
            try
            {
                var source = new DoubleDataSeries();
                new TaRma(source, 0);
                Console.WriteLine("ERROR: Должно было быть исключение для length = 0");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"OK: Перехвачено исключение для length = 0: {ex.Message}");
            }
            
            try
            {
                var source = new DoubleDataSeries();
                source.Add(1.0);
                source.Add(2.0);
                new TaRma(source, 5); // period > length
                Console.WriteLine("ERROR: Должно было быть исключение для period > series length");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"OK: Перехвачено исключение для period > series length: {ex.Message}");
            }
            
            Console.WriteLine();
        }

        /// <summary>
        /// Запуск всех тестов
        /// Run all tests
        /// </summary>
        public static void RunAllTests()
        {
            Console.WriteLine("TSLab TaRma - Тестирование реализации");
            Console.WriteLine("TSLab TaRma - Implementation Testing");
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine();
            
            ValidationTest();
            BasicRmaTest();
            RmaWithNaNTest();
            ExtensionMethodsTest();
            
            Console.WriteLine("Все тесты завершены. (All tests completed.)");
        }
    }

    /// <summary>
    /// Главный класс для запуска тестов
    /// Main class for running tests
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            TaRmaTests.RunAllTests();
            
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}