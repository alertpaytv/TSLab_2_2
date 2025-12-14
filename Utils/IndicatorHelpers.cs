using System;
using System.Linq;

namespace TSLab.Utils
{
    /// <summary>
    /// Вспомогательные методы для работы с индикаторами и временными рядами
    /// Helper utilities for working with indicators and time series
    /// </summary>
    public static class IndicatorHelpers
    {
        /// <summary>
        /// Проверяет корректность входных данных для расчета индикатора
        /// Validates input data for indicator calculation
        /// </summary>
        /// <typeparam name="T">Тип элементов временного ряда (Type of time series elements)</typeparam>
        /// <param name="series">Входной временной ряд (Input time series)</param>
        /// <param name="period">Период расчета (Calculation period)</param>
        /// <param name="parameterName">Имя параметра для сообщения об ошибке (Parameter name for error message)</param>
        /// <exception cref="ArgumentNullException">Если series равен null (If series is null)</exception>
        /// <exception cref="ArgumentException">Если период некорректен (If period is invalid)</exception>
        public static void ValidateInputData<T>(T[]? series, int period, string parameterName = "series")
        {
            // Проверка на null
            if (series == null)
            {
                throw new ArgumentNullException(parameterName, $"Временной ряд не может быть null. (Time series cannot be null)");
            }

            // Проверка на пустой массив
            if (series.Length == 0)
            {
                throw new ArgumentException("Временной ряд не может быть пустым. (Time series cannot be empty)", parameterName);
            }

            // Проверка корректности периода
            if (period <= 0)
            {
                throw new ArgumentException($"Период должен быть больше 0. (Period must be greater than 0). Текущее значение: {period}", "period");
            }

            if (period > series.Length)
            {
                throw new ArgumentException($"Период ({period}) не может быть больше длины временного ряда ({series.Length}). (Period cannot be greater than time series length)");
            }
        }

        /// <summary>
        /// Проверяет корректность периода для индикатора
        /// Validates indicator period
        /// </summary>
        /// <param name="period">Период для проверки (Period to validate)</param>
        /// <param name="seriesLength">Длина временного ряда (Length of time series)</param>
        /// <param name="parameterName">Имя параметра (Parameter name)</param>
        /// <exception cref="ArgumentException">Если период некорректен (If period is invalid)</exception>
        public static void ValidatePeriod(int period, int seriesLength, string parameterName = "period")
        {
            if (period <= 0)
            {
                throw new ArgumentException($"Параметр '{parameterName}' должен быть больше 0. (Parameter must be greater than 0)", parameterName);
            }

            if (period > seriesLength)
            {
                throw new ArgumentException($"Параметр '{parameterName}' ({period}) не может быть больше длины ряда ({seriesLength}). (Cannot be greater than series length)", parameterName);
            }
        }

        /// <summary>
        /// Безопасный доступ к элементу временного ряда с обработкой отсутствующих значений
        /// Safe access to time series element with handling of missing values
        /// </summary>
        /// <param name="series">Временной ряд (Time series)</param>
        /// <param name="index">Индекс элемента (Element index)</param>
        /// <returns>
        /// Значение элемента или double.NaN если элемент отсутствует или равен null
        /// Element value or double.NaN if element is missing or null
        /// </returns>
        /// <exception cref="ArgumentNullException">Если series равен null (If series is null)</exception>
        /// <exception cref="ArgumentOutOfRangeException">Если индекс вне диапазона (If index is out of range)</exception>
        public static double SafeAccess(IDataSeries? series, int index)
        {
            // Проверка на null для series
            if (series == null)
            {
                return double.NaN;
            }

            // Проверка на корректность индекса
            if (index < 0 || index >= series.Count)
            {
                return double.NaN;
            }

            // Получаем значение и проверяем его
            var value = series[index];
            
            // Если значение null или равно нулю (для индикаторов нулевое значение может означать отсутствие данных)
            if (value == null || double.IsNaN((double)value))
            {
                return double.NaN;
            }

            // Преобразуем в double и проверяем на NaN
            var result = Convert.ToDouble(value);
            return double.IsNaN(result) ? double.NaN : result;
        }

        /// <summary>
        /// Безопасный доступ к элементу массива с обработкой отсутствующих значений
        /// Safe access to array element with handling of missing values
        /// </summary>
        /// <param name="array">Массив значений (Array of values)</param>
        /// <param name="index">Индекс элемента (Element index)</param>
        /// <returns>
        /// Значение элемента или double.NaN если элемент отсутствует или некорректен
        /// Element value or double.NaN if element is missing or invalid
        /// </returns>
        public static double SafeAccess(double[]? array, int index)
        {
            // Проверка на null для массива
            if (array == null || index < 0 || index >= array.Length)
            {
                return double.NaN;
            }

            // Получаем значение и проверяем его
            var value = array[index];
            return double.IsNaN(value) ? double.NaN : value;
        }

        /// <summary>
        /// Расчет простого скользящего среднего (SMA) за последние N периодов
        /// Simple Moving Average (SMA) calculation over the last N periods
        /// </summary>
        /// <param name="series">Временной ряд для расчета SMA (Time series for SMA calculation)</param>
        /// <param name="period">Период для расчета SMA (SMA calculation period)</param>
        /// <returns>
        /// Значение SMA или double.NaN если расчет невозможен
        /// SMA value or double.NaN if calculation is not possible
        /// </returns>
        /// <exception cref="ArgumentNullException">Если series равен null (If series is null)</exception>
        /// <exception cref="ArgumentException">Если период некорректен (If period is invalid)</exception>
        public static double CalculateSMA(IDataSeries? series, int period)
        {
            // Валидация входных данных
            if (series == null)
            {
                throw new ArgumentNullException(nameof(series), "Временной ряд не может быть null. (Time series cannot be null)");
            }

            ValidatePeriod(period, series.Count, nameof(period));

            // Если данных недостаточно для расчета, возвращаем NaN
            if (series.Count < period)
            {
                return double.NaN;
            }

            // Подсчет количества валидных (не-NaN) значений в последних period элементах
            int validCount = 0;
            double sum = 0.0;

            // Проходим по последним 'period' элементам
            for (int i = series.Count - period; i < series.Count; i++)
            {
                double value = SafeAccess(series, i);
                
                // Если значение валидно (не NaN), добавляем его к сумме
                if (!double.IsNaN(value))
                {
                    sum += value;
                    validCount++;
                }
            }

            // Если все значения в периоде некорректны, возвращаем NaN
            if (validCount == 0)
            {
                return double.NaN;
            }

            // Возвращаем среднее арифметическое валидных значений
            return sum / validCount;
        }

        /// <summary>
        /// Расчет простого скользящего среднего (SMA) для массива double значений
        /// Simple Moving Average (SMA) calculation for double array
        /// </summary>
        /// <param name="values">Массив значений (Array of values)</param>
        /// <param name="period">Период для расчета SMA (SMA calculation period)</param>
        /// <returns>
        /// Значение SMA или double.NaN если расчет невозможен
        /// SMA value or double.NaN if calculation is not possible
        /// </returns>
        public static double CalculateSMA(double[]? values, int period)
        {
            // Валидация входных данных
            ValidateInputData(values, period, nameof(values));

            // Если данных недостаточно для расчета, возвращаем NaN
            if (values.Length < period)
            {
                return double.NaN;
            }

            // Подсчет суммы последних period элементов
            double sum = 0.0;

            // Проходим по последним 'period' элементам
            for (int i = values.Length - period; i < values.Length; i++)
            {
                double value = values[i];
                
                // Если значение NaN, пропускаем его
                if (double.IsNaN(value))
                {
                    continue;
                }

                sum += value;
            }

            // Подсчет количества валидных значений
            int validCount = 0;
            for (int i = values.Length - period; i < values.Length; i++)
            {
                if (!double.IsNaN(values[i]))
                {
                    validCount++;
                }
            }

            // Если все значения в периоде некорректны, возвращаем NaN
            if (validCount == 0)
            {
                return double.NaN;
            }

            // Возвращаем среднее арифметическое валидных значений
            return sum / validCount;
        }

        /// <summary>
        /// Проверяет, является ли значение NaN или null
        /// Checks if value is NaN or null
        /// </summary>
        /// <param name="value">Значение для проверки (Value to check)</param>
        /// <returns>True если значение некорректно, иначе False (True if value is invalid, otherwise False)</returns>
        public static bool IsInvalidValue(object? value)
        {
            if (value == null)
            {
                return true;
            }

            if (value is double doubleValue)
            {
                return double.IsNaN(doubleValue);
            }

            if (value is float floatValue)
            {
                return float.IsNaN(floatValue);
            }

            return false;
        }

        /// <summary>
        /// Проверяет корректность индекса для доступа к временному ряду
        /// Validates index for time series access
        /// </summary>
        /// <param name="index">Индекс для проверки (Index to validate)</param>
        /// <param name="seriesLength">Длина временного ряда (Length of time series)</param>
        /// <returns>True если индекс корректен (True if index is valid)</returns>
        public static bool IsValidIndex(int index, int seriesLength)
        {
            return index >= 0 && index < seriesLength;
        }
    }
}