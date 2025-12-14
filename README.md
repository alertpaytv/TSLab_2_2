# TSLab Utils - Helper Utilities

## Обзор (Overview)

Данный проект содержит вспомогательные утилиты для разработки индикаторов в TSLab, включая валидацию входных данных, безопасный доступ к временным рядам и реализацию технических индикаторов.

This project contains helper utilities for developing indicators in TSLab, including input validation, safe access to time series, and technical indicator implementations.

## Структура проекта (Project Structure)

```
├── Utils/
│   └── IndicatorHelpers.cs      # Основные вспомогательные методы
├── DataSource/
│   └── IDataSeries.cs           # Интерфейсы для работы с временными рядами
├── TSLab.Indicators.csproj      # Файл проекта
└── README.md                    # Документация
```

## Основные возможности (Key Features)

### 1. Валидация входных данных (Input Data Validation)

Методы для проверки корректности входных параметров с информативными сообщениями об ошибках.

Methods for validating input parameters with informative error messages.

```csharp
// Проверка временного ряда и периода
IndicatorHelpers.ValidateInputData(series, period);

// Проверка только периода
IndicatorHelpers.ValidatePeriod(period, seriesLength);
```

### 2. Безопасный доступ к данным (Safe Data Access)

Методы для безопасного получения значений из временных рядов с обработкой отсутствующих данных.

Methods for safely retrieving values from time series with handling of missing data.

```csharp
// Безопасный доступ к IDataSeries
double value = IndicatorHelpers.SafeAccess(dataSeries, index);

// Безопасный доступ к массиву double
double arrayValue = IndicatorHelpers.SafeAccess(doubleArray, index);
```

### 3. Простое скользящее среднее (Simple Moving Average)

Реализация SMA с обработкой отсутствующих значений.

SMA implementation with missing value handling.

```csharp
// Расчет SMA для IDataSeries
double sma = IndicatorHelpers.CalculateSMA(dataSeries, period);

// Расчет SMA для массива double
double smaArray = IndicatorHelpers.CalculateSMA(values, period);
```

## Интерфейсы (Interfaces)

### IDataSeries

Базовый интерфейс для работы с временными рядами в TSLab.

Base interface for working with time series in TSLab.

```csharp
public interface IDataSeries
{
    int Count { get; }
    object? this[int index] { get; }
    bool HasData(int index);
    DateTime GetTime(int index);
}
```

### IDataSeries<T>

Типизированный интерфейс для числовых временных рядов.

Typed interface for numeric time series.

## Использование (Usage)

### Пример создания простого индикатора (Simple Indicator Creation Example)

```csharp
using TSLab.Utils;
using TSLab.DataSource;

public class CustomIndicator
{
    public static double[] Calculate(IDataSeries source, int period)
    {
        var result = new double[source.Count];
        
        for (int i = 0; i < source.Count; i++)
        {
            // Валидация входных данных
            if (i < period - 1)
            {
                result[i] = double.NaN;
                continue;
            }
            
            // Расчет SMA с помощью вспомогательного метода
            result[i] = IndicatorHelpers.CalculateSMA(source, period);
        }
        
        return result;
    }
}
```

### Пример работы с отсутствующими данными (Handling Missing Data Example)

```csharp
// Создание тестового ряда с отсутствующими данными
var series = new DoubleDataSeries();
series.Add(10.0);
series.Add(double.NaN);  // Пропущенное значение
series.Add(12.0);
series.Add(11.0);

// Безопасный доступ с обработкой NaN
double safeValue = IndicatorHelpers.SafeAccess(series, 1); // Вернет double.NaN

// Расчет SMA с игнорированием отсутствующих данных
double sma = IndicatorHelpers.CalculateSMA(series, 2); // Рассчитается по доступным значениям
```

## Обработка ошибок (Error Handling)

Все методы включают полную валидацию входных параметров и генерируют информативные исключения:

All methods include complete input parameter validation and generate informative exceptions:

- `ArgumentNullException` - для null параметров
- `ArgumentException` - для некорректных значений параметров
- `ArgumentOutOfRangeException` - для выхода индексов за допустимые границы

## Документация (Documentation)

Все методы содержат полную XML документацию на английском и русском языках.

All methods include complete XML documentation in English and Russian.

## Требования (Requirements)

- .NET 6.0 или выше
- Поддержка nullable reference types