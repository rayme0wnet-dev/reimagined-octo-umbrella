using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

class Fraction
{
    private readonly int numerator;
    private readonly int denominator;

    public int Numerator => numerator;
    public int Denominator => denominator;

    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
            throw new ArgumentException("Знаменатель не может быть равен нулю!");

        // Знак всегда хранится в числителе
        if (denominator < 0)
        {
            numerator = checked(-numerator);
            denominator = checked(-denominator);
        }

        this.numerator = numerator;
        this.denominator = denominator;
    }

    // Создание дроби из long-значений (промежуточные вычисления без переполнения int)
    private static Fraction FromLong(long n, long d)
    {
        if (d == 0)
            throw new ArgumentException("Знаменатель не может быть равен нулю!");
        if (d < 0) { n = -n; d = -d; }

        long g = GCD(n, d);
        // Сокращаем только если иначе значение не влезет в int
        if (n > int.MaxValue || n < int.MinValue || d > int.MaxValue)
        {
            n /= g;
            d /= g;
        }
        return new Fraction(checked((int)n), checked((int)d));
    }

    private static long GCD(long a, long b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        while (b != 0)
        {
            long t = b;
            b = a % b;
            a = t;
        }
        return a == 0 ? 1 : a;
    }

    // Возвращает несократимую дробь
    public Fraction Simplify()
    {
        long g = GCD(numerator, denominator);
        return new Fraction((int)(numerator / g), (int)(denominator / g));
    }

    public Fraction Add(Fraction o) =>
        FromLong((long)numerator * o.denominator + (long)o.numerator * denominator,
                 (long)denominator * o.denominator);

    public Fraction Subtract(Fraction o) =>
        FromLong((long)numerator * o.denominator - (long)o.numerator * denominator,
                 (long)denominator * o.denominator);

    public Fraction Multiply(Fraction o) =>
        FromLong((long)numerator * o.numerator, (long)denominator * o.denominator);

    public Fraction Divide(Fraction o)
    {
        if (o.numerator == 0)
            throw new DivideByZeroException("Делить на ноль нельзя!");
        return FromLong((long)numerator * o.denominator, (long)denominator * o.numerator);
    }

    // -1, 0 или 1
    public int Compare(Fraction o) =>
        ((long)numerator * o.denominator).CompareTo((long)o.numerator * denominator);

    public bool IsProper() => Math.Abs((long)numerator) < denominator;

    public Fraction Reciprocal()
    {
        if (numerator == 0)
            throw new DivideByZeroException("У нуля нет обратной дроби!");
        return new Fraction(denominator, numerator);
    }

    public Fraction Pow(int exponent)
    {
        Fraction baseFr = Simplify();
        if (exponent < 0)
        {
            baseFr = baseFr.Reciprocal();
            exponent = -exponent;
        }

        long n = 1, d = 1;
        for (int i = 0; i < exponent; i++)
        {
            n = checked(n * baseFr.numerator);
            d = checked(d * baseFr.denominator);
            if (n > int.MaxValue || n < int.MinValue || d > int.MaxValue)
                throw new OverflowException();
        }
        return new Fraction((int)n, (int)d);
    }

    public double ToDecimal() => (double)numerator / denominator;

    public string ToMixedNumber()
    {
        Fraction s = Simplify();
        int whole = s.numerator / s.denominator;
        int rem = Math.Abs(s.numerator % s.denominator);

        if (rem == 0) return whole.ToString();
        if (whole == 0) return s.ToString();
        return $"{whole} {rem}/{s.denominator}";
    }

    public override string ToString() => $"{numerator}/{denominator}";

    // Перегрузка операторов
    public static Fraction operator +(Fraction a, Fraction b) => a.Add(b);
    public static Fraction operator -(Fraction a, Fraction b) => a.Subtract(b);
    public static Fraction operator *(Fraction a, Fraction b) => a.Multiply(b);
    public static Fraction operator /(Fraction a, Fraction b) => a.Divide(b);

    public static bool operator ==(Fraction a, Fraction b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Compare(b) == 0;
    }

    public static bool operator !=(Fraction a, Fraction b) => !(a == b);

    public override bool Equals(object obj) => obj is Fraction f && this == f;

    public override int GetHashCode()
    {
        Fraction s = Simplify();
        return HashCode.Combine(s.numerator, s.denominator);
    }
}

class Program
{
    static readonly List<string> history = new List<string>();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        do
        {
            Console.WriteLine("================================");
            Console.WriteLine("       КАЛЬКУЛЯТОР ДРОБЕЙ");
            Console.WriteLine("================================\n");

            Console.WriteLine("Введите первую дробь:");
            Fraction a = ReadFraction();
            Console.WriteLine("\nВведите вторую дробь:");
            Fraction b = ReadFraction();

            Console.WriteLine("\nВыберите операцию:");
            Console.WriteLine("1. Сложение");
            Console.WriteLine("2. Вычитание");
            Console.WriteLine("3. Умножение");
            Console.WriteLine("4. Деление");
            Console.WriteLine("5. Сравнение");
            Console.WriteLine("6. Сокращение (первой дроби)");
            Console.WriteLine("7. Возведение первой дроби в степень");
            Console.WriteLine("8. Обратная дробь (для первой дроби)");
            Console.WriteLine("9. Информация о первой дроби");
            Console.WriteLine("10. История вычислений\n");

            int choice = ReadInt("Ваш выбор: ", 1, 10);
            Console.WriteLine("\nРезультат:");

            try
            {
                Execute(choice, a, b);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: результат слишком велик для типа int.");
            }

            Console.WriteLine();
        } while (AskContinue());

        Console.WriteLine("Работа завершена.");
    }

    static void Execute(int choice, Fraction a, Fraction b)
    {
        switch (choice)
        {
            case 1: ShowResult($"{a} + {b}", a + b); break;
            case 2: ShowResult($"{a} - {b}", a - b); break;
            case 3: ShowResult($"{a} × {b}", a * b); break;
            case 4: ShowResult($"{a} ÷ {b}", a / b); break;
            case 5:
                int cmp = a.Compare(b);
                string sign = cmp > 0 ? ">" : cmp < 0 ? "<" : "==";
                string line = $"{a} {sign} {b}";
                Console.WriteLine(line);
                history.Add(line);
                break;
            case 6:
                ShowResult($"Сокращение {a}", a);
                break;
            case 7:
                int exp = ReadInt("Степень (целое число): ", -20, 20);
                ShowResult($"({a})^{exp}", a.Pow(exp));
                break;
            case 8:
                ShowResult($"Обратная к {a}", a.Reciprocal());
                break;
            case 9:
                Fraction s = a.Simplify();
                Console.WriteLine($"Дробь: {a} (сокращённая: {s})");
                Console.WriteLine(a.IsProper() ? "Правильная дробь" : "Неправильная дробь");
                Console.WriteLine($"Смешанное число: {a.ToMixedNumber()}");
                Console.WriteLine($"Десятичная дробь: {a.ToDecimal().ToString("0.#####", CultureInfo.CurrentCulture)}");
                break;
            case 10:
                if (history.Count == 0) Console.WriteLine("История пуста.");
                else
                    for (int i = 0; i < history.Count; i++)
                        Console.WriteLine($"{i + 1}. {history[i]}");
                break;
        }
    }

    // Показывает результат: исходная форма, сокращённая форма, смешанное число, десятичная дробь
    static void ShowResult(string expr, Fraction raw)
    {
        Fraction simple = raw.Simplify();
        string text = raw.ToString() == simple.ToString()
            ? $"{expr} = {simple}"
            : $"{expr} = {raw} = {simple}";

        Console.WriteLine(text);
        if (simple.Denominator != 1 && !simple.IsProper())
            Console.WriteLine($"Смешанное число: {simple.ToMixedNumber()}");
        Console.WriteLine($"Десятичная дробь: {simple.ToDecimal().ToString("0.#####", CultureInfo.CurrentCulture)}");

        history.Add(text);
    }

    static Fraction ReadFraction()
    {
        int n = ReadInt("Числитель: ");
        int d;
        while (true)
        {
            d = ReadInt("Знаменатель: ");
            if (d != 0) break;
            Console.WriteLine("Знаменатель не может быть равен нулю!");
        }
        return new Fraction(n, d);
    }

    static int ReadInt(string prompt, int min = int.MinValue + 1, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                return value;
            Console.WriteLine("Некорректный ввод, попробуйте ещё раз.");
        }
    }

    static bool AskContinue()
    {
        while (true)
        {
            Console.Write("Продолжить работу? Да / Нет: ");
            string s = (Console.ReadLine() ?? "").Trim().ToLower();
            if (s == "да" || s == "д" || s == "yes" || s == "y") return true;
            if (s == "нет" || s == "н" || s == "no" || s == "n") return false;
            Console.WriteLine("Введите «Да» или «Нет».");
        }
    }
}
