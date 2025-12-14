using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using TSLab.Utils;
using TSLab.DataSource;

#if TSLAB
using TSLab.Script.Handlers;
#endif

namespace TVindicators.Indicators
{
    /// <summary>
    /// Обработчик индикатора RMA (Running Moving Average) для TSLab
    /// RMA (Running Moving Average) indicator handler for TSLab
    /// 
    /// RMA представляет собой модификацию экспоненциального скользящего среднего,
    /// где сглаживание происходит с постоянным фактором alpha = 1.0/length.
    /// В отличие от EMA, RMA использует арифметическое среднее для первой точки,
    /// а затем переходит на рекурсивную формулу.
    /// 
    /// RMA is a modification of exponential moving average where smoothing occurs
    /// with constant alpha factor = 1.0/length. Unlike EMA, RMA uses arithmetic
    /// mean for the first point, then switches to recursive formula.
    /// </summary>
#if TSLAB
    [HandlerCategory("TV Indicators")]
    [HandlerName("RMA")]
    [Description("Running Moving Average - модификация EMA с постоянным коэффициентом сглаживания")]
#endif
    public class TaRma
    {
        private readonly IDataSeries _source;
        private readonly int _length;
        private readonly double[] _cache;
        private int _lastCalculatedBar = -1;

        /// <summary>
        /// Конструктор обработчика RMA
        /// RMA handler constructor
        /// </summary>
        /// <param name="source">Исходный временной ряд (Source time series)</param>
        /// <param name="length">Период для расчета RMA (RMA calculation period)</param>
        /// <exception cref="ArgumentNullException">Если source равен null (If source is null)</exception>
        /// <exception cref="ArgumentOutOfRangeException">Если period некорректен (If period is invalid)</exception>
        public TaRma(IDataSeries source, int length)
        {
            // Валидация входных параметров с использованием вспомогательных утилит
            // Input parameter validation using helper utilities
            if (source == null)
                throw new ArgumentNullException(nameof(source), "Исходный временной ряд не может быть null. (Source time series cannot be null)");
            
            if (length <= 0)
                throw new ArgumentOutOfRangeException(nameof(length), "Период должен быть больше 0. (Period must be greater than 0)");
            
            if (length > source.Count)
                throw new ArgumentOutOfRangeException(nameof(length), $"Период ({length}) не может быть больше длины временного ряда ({source.Count}). (Period cannot be greater than time series length)");

            _source = source;
            _length = length;
            _cache = new double[source.Count];
        }

        /// <summary>
        /// Получить значение RMA на указанном баре
        /// Get RMA value at specified bar
        /// </summary>
        /// <param name="index">Индекс бара (Bar index)</param>
        /// <returns>Значение RMA или double.NaN (RMA value or double.NaN)</returns>
        public double this[int index]
        {
            get
            {
                // Проверка корректности индекса
                // Index validation
                if (index < 0 || index >= _source.Count)
                    return double.NaN;

                // Проверяем, нужно ли пересчитывать до указанного бара
                // Check if recalculation is needed up to specified bar
                if (index <= _lastCalculatedBar)
                    return _cache[index];

                // Пересчитываем от последнего рассчитанного бара до текущего
                // Recalculate from last calculated bar to current
                for (int i = Math.Max(_lastCalculatedBar + 1, 0); i <= index; i++)
                {
                    _cache[i] = CalculateRmaValue(i);
                }

                _lastCalculatedBar = index;
                return _cache[index];
            }
        }

        /// <summary>
        /// Расчет значения RMA на указанном баре
        /// Calculate RMA value at specified bar
        /// </summary>
        /// <param name="index">Индекс бара для расчета (Bar index for calculation)</param>
        /// <returns>Значение RMA или double.NaN (RMA value or double.NaN)</returns>
        private double CalculateRmaValue(int index)
        {
            // Если недостаточно данных для расчета, возвращаем NaN
            // If insufficient data for calculation, return NaN
            if (index < _length - 1)
                return double.NaN;

            // Для первого валидного бара (индекс = _length - 1) используем SMA
            // For first valid bar (index = _length - 1) use SMA
            if (index == _length - 1)
            {
                return CalculateSMAForRange(index - _length + 1, index);
            }

            // Для последующих баров используем рекурсивную формулу RMA
            // For subsequent bars use recursive RMA formula
            double alpha = 1.0 / _length;
            double currentSource = IndicatorHelpers.SafeAccess(_source, index);
            double previousRma = _cache[index - 1];

            // Если текущее значение источника некорректно, возвращаем предыдущее значение RMA
            // If current source value is invalid, return previous RMA value
            if (double.IsNaN(currentSource))
            {
                return double.IsNaN(previousRma) ? CalculateSMAForRange(index - _length + 1, index) : previousRma;
            }

            // Если предыдущее значение RMA некорректно, используем SMA
            // If previous RMA value is invalid, use SMA
            if (double.IsNaN(previousRma))
            {
                return CalculateSMAForRange(index - _length + 1, index);
            }

            // Применяем рекурсивную формулу RMA: alpha * source + (1 - alpha) * previousRma
            // Apply recursive RMA formula: alpha * source + (1 - alpha) * previousRma
            return alpha * currentSource + (1.0 - alpha) * previousRma;
        }

        /// <summary>
        /// Расчет простого скользящего среднего для указанного диапазона
        /// Calculate Simple Moving Average for specified range
        /// </summary>
        /// <param name="startIndex">Начальный индекс (Start index)</param>
        /// <param name="endIndex">Конечный индекс (End index)</param>
        /// <returns>Значение SMA или double.NaN (SMA value or double.NaN)</returns>
        private double CalculateSMAForRange(int startIndex, int endIndex)
        {
            if (startIndex < 0 || endIndex >= _source.Count || startIndex > endIndex)
                return double.NaN;

            double sum = 0.0;
            int count = 0;

            // Суммируем валидные значения в диапазоне
            // Sum valid values in range
            for (int i = startIndex; i <= endIndex; i++)
            {
                double value = IndicatorHelpers.SafeAccess(_source, i);
                if (!double.IsNaN(value))
                {
                    sum += value;
                    count++;
                }
            }

            // Если нет валидных значений, возвращаем NaN
            // If no valid values, return NaN
            return count > 0 ? sum / count : double.NaN;
        }

        /// <summary>
        /// Получить все значения RMA
        /// Get all RMA values
        /// </summary>
        /// <returns>Массив значений RMA (Array of RMA values)</returns>
        public double[] GetAllValues()
        {
            var result = new double[_source.Count];
            for (int i = 0; i < _source.Count; i++)
            {
                result[i] = this[i];
            }
            return result;
        }

        /// <summary>
        /// Количество элементов в исходном временном ряду
        /// Number of elements in source time series
        /// </summary>
        public int Count => _source.Count;

        /// <summary>
        /// Период расчета RMA
        /// RMA calculation period
        /// </summary>
        public int Length => _length;

        /// <summary>
        /// Имя индикатора
        /// Indicator name
        /// </summary>
        public string Name => $"RMA({_length})";

        /// <summary>
        /// Очистить кэш и принудительно пересчитать все значения
        /// Clear cache and force recalculation of all values
        /// </summary>
        public void ClearCache()
        {
            _lastCalculatedBar = -1;
            Array.Clear(_cache, 0, _cache.Length);
        }
    }

    /// <summary>
    /// Статические методы для создания обработчиков RMA
    /// Static methods for creating RMA handlers
    /// </summary>
    public static class TaRmaExtensions
    {
        /// <summary>
        /// Создать новый обработчик RMA для указанного временного ряда
        /// Create new RMA handler for specified time series
        /// </summary>
        /// <param name="source">Исходный временной ряд (Source time series)</param>
        /// <param name="length">Период для расчета RMA (RMA calculation period)</param>
        /// <returns>Новый экземпляр TaRma (New TaRma instance)</returns>
        /// <exception cref="ArgumentNullException">Если source равен null (If source is null)</exception>
        /// <exception cref="ArgumentOutOfRangeException">Если period некорректен (If period is invalid)</exception>
        public static TaRma Rma(this IDataSeries source, int length)
        {
            return new TaRma(source, length);
        }

        /// <summary>
        /// Получить значение RMA на последнем баре
        /// Get RMA value at last bar
        /// </summary>
        /// <param name="rma">Экземпляр RMA (RMA instance)</param>
        /// <returns>Значение RMA на последнем баре (RMA value at last bar)</returns>
        public static double GetLastValue(this TaRma rma)
        {
            if (rma == null)
                throw new ArgumentNullException(nameof(rma));
            
            return rma[rma.Count - 1];
        }

        /// <summary>
        /// Получить массив значений RMA для указанного диапазона
        /// Get array of RMA values for specified range
        /// </summary>
        /// <param name="rma">Экземпляр RMA (RMA instance)</param>
        /// <param name="startIndex">Начальный индекс (Start index)</param>
        /// <param name="endIndex">Конечный индекс (End index)</param>
        /// <returns>Массив значений RMA (Array of RMA values)</returns>
        public static double[] GetValues(this TaRma rma, int startIndex, int endIndex)
        {
            if (rma == null)
                throw new ArgumentNullException(nameof(rma));
            
            if (startIndex < 0 || endIndex >= rma.Count || startIndex > endIndex)
                throw new ArgumentOutOfRangeException("Индексы выходят за границы диапазона. (Indices are out of range)");

            var result = new double[endIndex - startIndex + 1];
            for (int i = startIndex; i <= endIndex; i++)
            {
                result[i - startIndex] = rma[i];
            }
            return result;
        }
    }
}