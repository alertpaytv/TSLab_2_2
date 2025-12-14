using System;
using System.Collections.Generic;

namespace TSLab.DataSource
{
    /// <summary>
    /// Интерфейс для доступа к временным рядам данных в TSLab
    /// Interface for accessing time series data in TSLab
    /// </summary>
    public interface IDataSeries
    {
        /// <summary>
        /// Количество элементов в ряду
        /// Number of elements in the series
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Доступ к элементу ряда по индексу
        /// Access to series element by index
        /// </summary>
        /// <param name="index">Индекс элемента (Element index)</param>
        /// <returns>Значение элемента (Element value)</returns>
        object? this[int index] { get; }

        /// <summary>
        /// Проверяет наличие данных на указанном баре
        /// Checks for data availability at specified bar
        /// </summary>
        /// <param name="index">Индекс бара (Bar index)</param>
        /// <returns>True если данные доступны (True if data is available)</returns>
        bool HasData(int index);

        /// <summary>
        /// Возвращает время для указанного бара
        /// Returns time for specified bar
        /// </summary>
        /// <param name="index">Индекс бара (Bar index)</param>
        /// <returns>Время бара (Bar time)</returns>
        DateTime GetTime(int index);
    }

    /// <summary>
    /// Специализированный интерфейс для числовых временных рядов
    /// Specialized interface for numeric time series
    /// </summary>
    /// <typeparam name="T">Тип числовых значений (Type of numeric values)</typeparam>
    public interface IDataSeries<T> : IDataSeries
    {
        /// <summary>
        /// Доступ к элементу ряда по индексу с типизированным возвратом
        /// Access to series element by index with typed return
        /// </summary>
        /// <param name="index">Индекс элемента (Element index)</param>
        /// <returns>Значение элемента (Element value)</returns>
        new T? this[int index] { get; }
    }

    /// <summary>
    /// Базовый класс для реализации простых временных рядов
    /// Base class for implementing simple time series
    /// </summary>
    /// <typeparam name="T">Тип значений в ряду (Type of values in series)</typeparam>
    public abstract class BaseDataSeries<T> : IDataSeries<T>
    {
        protected readonly List<T?> _data = new List<T?>();

        /// <summary>
        /// Количество элементов в ряду
        /// Number of elements in the series
        /// </summary>
        public int Count => _data.Count;

        /// <summary>
        /// Доступ к элементу по индексу
        /// Access to element by index
        /// </summary>
        /// <param name="index">Индекс элемента (Element index)</param>
        /// <returns>Значение элемента (Element value)</returns>
        public virtual T? this[int index] => (index >= 0 && index < Count) ? _data[index] : default;

        /// <summary>
        /// Не типизированный доступ к элементу
        /// Non-typed access to element
        /// </summary>
        /// <param name="index">Индекс элемента (Element index)</param>
        /// <returns>Значение элемента (Element value)</returns>
        object? IDataSeries.this[int index] => this[index];

        /// <summary>
        /// Проверяет наличие данных на указанном баре
        /// Checks for data availability at specified bar
        /// </summary>
        /// <param name="index">Индекс бара (Bar index)</param>
        /// <returns>True если данные доступны (True if data is available)</returns>
        public virtual bool HasData(int index)
        {
            return index >= 0 && index < Count && _data[index] != null;
        }

        /// <summary>
        /// Возвращает время для указанного бара
        /// Returns time for specified bar
        /// </summary>
        /// <param name="index">Индекс бара (Bar index)</param>
        /// <returns>Время бара (Bar time)</returns>
        public virtual DateTime GetTime(int index)
        {
            // Базовая реализация - возвращает текущее время для всех баров
            // Basic implementation - returns current time for all bars
            return DateTime.Now;
        }

        /// <summary>
        /// Добавляет новое значение в ряд
        /// Adds new value to series
        /// </summary>
        /// <param name="value">Значение для добавления (Value to add)</param>
        public virtual void Add(T? value)
        {
            _data.Add(value);
        }

        /// <summary>
        /// Очищает ряд данных
        /// Clears data series
        /// </summary>
        public virtual void Clear()
        {
            _data.Clear();
        }
    }

    /// <summary>
    /// Реализация временного ряда для дробных чисел
    /// Implementation of time series for floating point numbers
    /// </summary>
    public class DoubleDataSeries : BaseDataSeries<double>
    {
        /// <summary>
        /// Доступ к элементу по индексу с проверкой на NaN
        /// Access to element by index with NaN checking
        /// </summary>
        /// <param name="index">Индекс элемента (Element index)</param>
        /// <returns>Значение элемента или null (Element value or null)</returns>
        public override double? this[int index]
        {
            get
            {
                if (index >= 0 && index < Count)
                {
                    var value = base[index];
                    return value.HasValue && !double.IsNaN(value.Value) ? value : null;
                }
                return null;
            }
        }

        /// <summary>
        /// Добавляет новое значение в ряд
        /// Adds new value to series
        /// </summary>
        /// <param name="value">Значение для добавления (Value to add)</param>
        public override void Add(double? value)
        {
            // Если значение равно NaN, сохраняем его как null
            if (value.HasValue && double.IsNaN(value.Value))
            {
                base.Add(null);
            }
            else
            {
                base.Add(value);
            }
        }
    }
}