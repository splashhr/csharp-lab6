using System;
using System.Globalization;
using System.Text;

namespace Lab6
{
    /// <summary>Меню лабораторной работы и демонстрация всех заданий.</summary>
    internal static class Program
    {
        private const int MinCoordinate = -100;
        private const int MaxCoordinate = 100;
        private const string Menu = """
            Лабораторная работа №6. Делегаты, интерфейсы и шаблоны ООП
            1 - калькулятор на делегатах
            2 - расширяющие методы
            3 - анонимные типы
            4 - кот и интерфейс мяуканья
            5 - дроби
            0 - выход
            """;

        /// <summary>Точка входа: показывает меню и запускает выбранное задание.</summary>
        private static void Main()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            int taskNumber;
            while (true)
            {
                Console.WriteLine(Menu);
                taskNumber = ConsoleInput.ReadInt32("Номер задания: ", 0, 5);
                if (taskNumber == 0)
                {
                    return;
                }

                RunTask(taskNumber);
            }
        }

        /// <summary>Запускает задание и выводит сообщение, если в нём возникла ошибка.</summary>
        /// <param name="taskNumber">Номер задания от 1 до 5.</param>
        private static void RunTask(int taskNumber)
        {
            Console.WriteLine();
            try
            {
                switch (taskNumber)
                {
                    case 1:
                        ShowCalculator();
                        break;
                    case 2:
                        ShowExtensions();
                        break;
                    case 3:
                        ShowAnonymousTypes();
                        break;
                    case 4:
                        ShowCats();
                        break;
                    case 5:
                        ShowFractions();
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(taskNumber));
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: результат не помещается в тип int.");
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine($"Ошибка: {exception.Message}");
            }

            Console.WriteLine();
        }

        /// <summary>Задание 1: экземпляры делегата и передача делегата в метод.</summary>
        private static void ShowCalculator()
        {
            Console.WriteLine("Задание 1.1. Базовый делегат");
            var a = ConsoleInput.ReadInt32("a = ", int.MinValue, int.MaxValue);
            var b = ConsoleInput.ReadInt32("b = ", int.MinValue, int.MaxValue);

            MathOperation add = Calculator.Add;
            MathOperation subtract = Calculator.Subtract;
            MathOperation multiply = Calculator.Multiply;
            Console.WriteLine($"add({a}, {b}) = {add(a, b)}");
            Console.WriteLine($"subtract({a}, {b}) = {subtract(a, b)}");
            Console.WriteLine($"multiply({a}, {b}) = {multiply(a, b)}");

            Console.WriteLine();
            Console.WriteLine("Задание 1.2. Делегат как параметр");
            Console.WriteLine($"Calculate({a}, {b}, Add) = {Calculator.Calculate(a, b, Calculator.Add)}");
            Console.WriteLine($"Calculate({a}, {b}, Subtract) = {Calculator.Calculate(a, b, Calculator.Subtract)}");
            Console.WriteLine($"Calculate({a}, {b}, Multiply) = {Calculator.Calculate(a, b, Calculator.Multiply)}");
        }

        /// <summary>Задание 2: проверка палиндрома и сумма чётных чисел.</summary>
        private static void ShowExtensions()
        {
            Console.WriteLine("Задание 2.1. Палиндром");
            var text = ConsoleInput.ReadText("Строка: ");
            var answer = text.IsPalindrome() ? "палиндром" : "не палиндром";
            Console.WriteLine($"«{text}» - {answer}");

            Console.WriteLine();
            Console.WriteLine("Задание 2.2. Сумма чётных чисел");
            var numbers = ConsoleInput.ReadIntList("Числа через пробел: ");
            Console.WriteLine($"SumEven() = {numbers.SumEven()}");
        }

        /// <summary>Задание 3: анонимный тип из объекта книги и массив анонимных координат.</summary>
        private static void ShowAnonymousTypes()
        {
            Console.WriteLine("Задание 3.1. Анонимный тип из объекта");
            var book = new Book("Мастер и Маргарита", "Михаил Булгаков", 1967);
            Console.WriteLine($"Книга: {book}");
            var shortBook = new
            {
                book.Title,
                book.Author,
            };
            Console.WriteLine($"Анонимный объект: Title = {shortBook.Title}, Author = {shortBook.Author}");

            Console.WriteLine();
            Console.WriteLine("Задание 3.2. Массив анонимных типов");
            var random = Random.Shared;
            var points = new[]
            {
                new { X = NextCoordinate(random), Y = NextCoordinate(random) },
                new { X = NextCoordinate(random), Y = NextCoordinate(random) },
                new { X = NextCoordinate(random), Y = NextCoordinate(random) },
                new { X = NextCoordinate(random), Y = NextCoordinate(random) },
                new { X = NextCoordinate(random), Y = NextCoordinate(random) },
            };
            foreach (var point in points)
            {
                Console.WriteLine($"X = {point.X}, Y = {point.Y}");
            }
        }

        /// <summary>Задание 4: кот, интерфейс мяуканья и подсчёт мяуканий без изменения кота.</summary>
        private static void ShowCats()
        {
            Console.WriteLine("Задание 4.1. Кот мяукает");
            var barsik = new Cat("Барсик");
            Console.WriteLine(barsik);
            barsik.Meow();
            barsik.Meow(3);

            Console.WriteLine();
            Console.WriteLine("Задание 4.2. Интерфейс мяуканья");
            var meowables = new IMeowable[]
            {
                barsik,
                new Cat("Мурка"),
                new Cat("Пушок"),
                new Robot("Р2"),
            };
            MeowFunctions.MeowAll(meowables);

            Console.WriteLine();
            Console.WriteLine("Задание 4.3. Количество мяуканий");
            var cat = new Cat("Васька");
            var counter = new MeowCounter(cat);
            var withCounter = new IMeowable[]
            {
                counter,
                new Cat("Мурка"),
                counter,
                counter,
                counter,
                counter,
            };
            MeowFunctions.MeowAll(withCounter);
            Console.WriteLine($"Сколько раз мяукал {cat.Name}: {counter.Count}");

            Console.WriteLine();
            Console.WriteLine("Проверка входных данных:");
            ShowError(barsik, 0);
        }

        /// <summary>Пытается заставить кота мяукнуть заданное число раз и показывает ошибку.</summary>
        /// <param name="cat">Кот.</param>
        /// <param name="count">Число мяуканий.</param>
        private static void ShowError(Cat cat, int count)
        {
            try
            {
                cat.Meow(count);
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine($"Meow({count}): число мяуканий должно быть не меньше 1.");
            }
        }

        /// <summary>Задание 5: операции с дробями, сравнение, клонирование и кэширующая дробь.</summary>
        private static void ShowFractions()
        {
            Console.WriteLine("Задание 5.1. Дроби");
            var f1 = new Fraction(1, 3);
            var f2 = new Fraction(2, 3);
            var f3 = new Fraction(3, 4);
            var negative = new Fraction(1, -4);
            const int Number = 2;
            Console.WriteLine($"f1 = {f1}, f2 = {f2}, f3 = {f3}, new Fraction(1, -4) = {negative}");
            Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
            Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
            Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
            Console.WriteLine($"{f1} / {f2} = {f1 / f2}");
            Console.WriteLine($"{f1} + {Number} = {f1 + Number}");
            Console.WriteLine($"{f1} - {Number} = {f1 - Number}");
            Console.WriteLine($"{f1} * {Number} = {f1 * Number}");
            Console.WriteLine($"{f1} / {Number} = {f1 / Number}");
            Console.WriteLine($"{Number} + {f3} = {Number + f3}");
            Console.WriteLine($"{Number} - {f3} = {Number - f3}");
            Console.WriteLine($"{Number} * {f3} = {Number * f3}");
            Console.WriteLine($"{Number} / {f3} = {Number / f3}");
            Console.WriteLine($"{f3} + {negative} = {f3 + negative}");
            Console.WriteLine($"(f1 + f2) / f3 - 5 = {(f1 + f2) / f3 - 5}");
            Console.WriteLine($"Исходные дроби не изменились: {f1}, {f2}, {f3}");
            try
            {
                Console.WriteLine($"{f1} / 0 = {f1 / 0}");
            }
            catch (DivideByZeroException exception)
            {
                Console.WriteLine($"{f1} / 0: {exception.Message}");
            }

            Console.WriteLine();
            Console.WriteLine("Задание 5.2. Сравнение дробей");
            var half = new Fraction(1, 2);
            Console.WriteLine($"{half} и 1/2: Equals = {half.Equals(new Fraction(1, 2))}");
            Console.WriteLine($"{half} и 2/4: Equals = {half.Equals(new Fraction(2, 4))}");
            Console.WriteLine($"{half} и {f1}: Equals = {half.Equals(f1)}");

            Console.WriteLine();
            Console.WriteLine("Задание 5.3. Клонирование");
            var copy = (Fraction)half.Clone();
            Console.WriteLine($"Копия: {copy}; Equals = {copy.Equals(half)}");
            Console.WriteLine($"Тот же объект: {ReferenceEquals(copy, half)}");
            copy.SetNumerator(5);
            Console.WriteLine($"После copy.SetNumerator(5): копия {copy}, оригинал {half}");

            Console.WriteLine();
            Console.WriteLine("Задание 5.4. Интерфейс IFraction и кэширование");
            Console.WriteLine("Обычная дробь:");
            UseFraction(new Fraction(1, 3));
            Console.WriteLine("Кэширующая дробь:");
            var cached = new CachedFraction(1, 3);
            UseFraction(cached);
            Console.WriteLine($"Значение вычислялось раз: {cached.CalculationCount} (GetValue вызывался 4 раза)");
        }

        /// <summary>Работает с дробью только через интерфейс: читает значение и меняет дробь.</summary>
        /// <param name="fraction">Любая дробь, реализующая <see cref="IFraction"/>.</param>
        private static void UseFraction(IFraction fraction)
        {
            Console.WriteLine($"  {fraction}: GetValue() = {FormatValue(fraction.GetValue())}");
            Console.WriteLine($"  {fraction}: GetValue() = {FormatValue(fraction.GetValue())}");
            fraction.SetNumerator(2);
            fraction.SetDenominator(-5);
            Console.WriteLine($"  После SetNumerator(2) и SetDenominator(-5): {fraction}");
            Console.WriteLine($"  {fraction}: GetValue() = {FormatValue(fraction.GetValue())}");
            Console.WriteLine($"  {fraction}: GetValue() = {FormatValue(fraction.GetValue())}");
        }

        /// <summary>Возвращает случайную координату.</summary>
        /// <param name="random">Генератор случайных чисел.</param>
        /// <returns>Число от <see cref="MinCoordinate"/> до <see cref="MaxCoordinate"/>.</returns>
        private static int NextCoordinate(Random random)
        {
            return random.Next(MinCoordinate, MaxCoordinate + 1);
        }

        /// <summary>Форматирует вещественное число с точностью до четырёх знаков.</summary>
        /// <param name="value">Число.</param>
        /// <returns>Строка с числом.</returns>
        private static string FormatValue(double value)
        {
            return value.ToString("0.####", CultureInfo.InvariantCulture);
        }
    }
}
