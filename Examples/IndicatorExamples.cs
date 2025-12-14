using System;
using TSLab.Utils;
using TSLab.DataSource;

namespace TSLab.Examples
{
    /// <summary>
    /// Примеры использования вспомогательных утилит для индикаторов
    /// Examples of using helper utilities for indicators
    /// </summary>
    public static class IndicatorExamples
    {
        /// <summary>
        /// Демонстрация валидации входных данных
        /// Demonstration of input data validation
        /// </summary>
        public static void DemonstrateValidation()
        {
            Console.WriteLine("=== Демонстрация валидации (Validation Demo) ===");
            
            try
            {
                // Тест 1: Null series
                IndicatorHelpers.ValidateInputData<string>(null, 10);
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Ошибка 1 (Error 1): {ex.Message}");
            }

            try
            {
                // Тест 2: Некорректный период
                var series = new double[] { 1, 2, 3, 4, 5 };
                IndicatorHelpers.ValidateInputData(series, 0);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка 2 (Error 2): {ex.Message}");
            }

            try
            {
                // Тест 3: Период больше длины ряда
                var series = new double[] { 1, 2, 3 };
                IndicatorHelpers.ValidateInputData(series, 5);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка 3 (Error 3): {ex.Message}");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Демонстрация безопасного доступа к данным
        /// Demonstration of safe data access
        /// </summary>
        public static void DemonstrateSafeAccess()
        {
            Console.WriteLine("=== Демонстрация безопасного доступа (Safe Access Demo) ===");
            
            // Создаем тестовый временной ряд
            var series = new DoubleDataSeries();
            series.Add(10.5);
            series.Add(12.3);
            series.Add(double.NaN); // Пропущенное значение
            series.Add(15.7);
            series.Add(18.2);

            // Тест безопасного доступа
            Console.WriteLine($"Безопасный доступ [0]: {IndicatorHelpers.SafeAccess(series, 0)}");
            Console.WriteLine($"Безопасный доступ [1]: {IndicatorHelpers.SafeAccess(series, 1)}");
            Console.WriteLine($"Безопасный доступ [2]: {IndicatorHelpers.SafeAccess(series, 2)}"); // Должен быть NaN
            Console.WriteLine($"Безопасный доступ [3]: {IndicatorHelpers.SafeAccess(series, 3)}");
            Console.WriteLine($"Безопасный доступ [10]: {IndicatorHelpers.SafeAccess(series, 10)}"); // Вне диапазона

            Console.WriteLine();
        }

        /// <summary>
        /// Демонстрация расчета SMA
        /// Demonstration of SMA calculation
        /// </summary>
        public static void DemonstrateSMA()
        {
            Console.WriteLine("=== Демонстрация расчета SMA (SMA Calculation Demo) ===");
            
            // Создаем тестовые данные
            var series = new DoubleDataSeries();
            series.Add(10.0);
            series.Add(12.0);
            series.Add(14.0);
            series.Add(16.0);
            series.Add(18.0);
            series.Add(20.0);
            series.Add(22.0);

            int period = 3;

            Console.WriteLine($"Расчет SMA с периодом {period}:");
            for (int i = 0; i < series.Count; i++)
            {
                double sma = IndicatorHelpers.CalculateSMA(series, period);
                double currentValue = IndicatorHelpers.SafeAccess(series, i);
                Console.WriteLine($"Бар {i}: Значение = {currentValue:F2}, SMA = {(double.IsNaN(sma) ? "NaN" : sma:F2)}");
            }

            Console.WriteLine();

            // Тест с отсутствующими данными
            Console.WriteLine("SMA с пропущенными данными:");
            var seriesWithGaps = new DoubleDataSeries();
            seriesWithGaps.Add(10.0);
            seriesWithGaps.Add(double.NaN);
            seriesWithGaps.Add(16.0);
            seriesWithGaps.Add(18.0);

            double smaWithGaps = IndicatorHelpers.CalculateSMA(seriesWithGaps, 2);
            Console.WriteLine($"SMA для данных с пропусками: {(double.IsNaN(smaWithGaps) ? "NaN" : smaWithGaps:F2)}");

            Console.WriteLine();
        }

        /// <summary>
        /// Пример простого пользовательского индикатора
        /// Example of a simple custom indicator
        /// </summary>
        /// <param name="source">Исходные данные (Source data)</param>
        /// <param name="period">Период индикатора (Indicator period)</param>
        /// <returns>Результирующий ряд (Result series)</returns>
        public static double[] CalculateCustomIndicator(IDataSeries source, int period)
        {
            // Валидация входных данных
            IndicatorHelpers.ValidateInputData(ToDoubleArray(source), period, nameof(source));
            
            var result = new double[source.Count];
            
            for (int i = 0; i < source.Count; i++)
            {
                // Для первых (period-1) элементов возвращаем NaN
                if (i < period - 1)
                {
                    result[i] = double.NaN;
                    continue;
                }
                
                // Расчет текущего значения индикатора
                // Здесь можно использовать различные логики
                // В данном примере используем модифицированный SMA
                result[i] = CalculateModifiedSMA(source, i, period);
            }
            
            return result;
        }

        /// <summary>
        /// Модифицированный SMA для примера
        /// Modified SMA for example
        /// </summary>
        private static double CalculateModifiedSMA(IDataSeries series, int currentIndex, int period)
        {
            if (currentIndex < period - 1)
            {
                return double.NaN;
            }

            double sum = 0;
            int count = 0;

            // Берем последние 'period' значений
            for (int i = currentIndex - period + 1; i <= currentIndex; i++)
            {
                double value = IndicatorHelpers.SafeAccess(series, i);
                if (!double.IsNaN(value))
                {
                    sum += value;
                    count++;
                }
            }

            return count > 0 ? sum / count : double.NaN;
        }

        /// <summary>
        /// Преобразование IDataSeries в массив double
        /// Conversion from IDataSeries to double array
        /// </summary>
        private static double[] ToDoubleArray(IDataSeries series)
        {
            var result = new double[series.Count];
            for (int i = 0; i < series.Count; i++)
            {
                result[i] = IndicatorHelpers.SafeAccess(series, i);
            }
            return result;
        }

        /// <summary>
        /// Демонстрация всех возможностей
        /// Demonstration of all features
        /// </summary>
        public static void RunAllDemos()
        {
            Console.WriteLine("TSLab Indicator Helpers - Демонстрация возможностей");
            Console.WriteLine("TSLab Indicator Helpers - Features Demonstration");
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine();

            DemonstrateValidation();
            DemonstrateSafeAccess();
            DemonstrateSMA();

            // Демонстрация пользовательского индикатора
            Console.WriteLine("=== Демонстрация пользовательского индикатора (Custom Indicator Demo) ===");
            
            var customSeries = new DoubleDataSeries();
            for (int i = 1; i <= 10; i++)
            {
                customSeries.Add(i * 2.0);
            }

            var result = CalculateCustomIndicator(customSeries, 3);
            
            Console.WriteLine("Результат пользовательского индикатора (Custom indicator results):");
            for (int i = 0; i < result.Length; i++)
            {
                Console.WriteLine($"Бар {i}: {result[i]:F2}");
            }

            Console.WriteLine();
            Console.WriteLine("Демонстрация завершена (Demo completed).");
        }
    }

    /// <summary>
    /// Главный класс для запуска демонстрации
    /// Main class for running demonstration
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            IndicatorExamples.RunAllDemos();
            
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}