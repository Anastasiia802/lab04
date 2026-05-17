using System;

public class ITriangle
{
    private double a;
    private double b;
    private string color;

    public ITriangle(double a, double b, string color)
    {
        this.a = a;
        this.b = b;
        this.color = color;
    }

    public object this[int i]
    {
        get
        {
            if (i == 0) return a;
            if (i == 1) return b;
            if (i == 2) return color;
            Console.WriteLine("Помилка: Невірний індекс");
            return null;
        }
        set
        {
            if (i == 0) a = Convert.ToDouble(value);
            else if (i == 1) b = Convert.ToDouble(value);
            else if (i == 2) color = Convert.ToString(value);
            else Console.WriteLine("Помилка: Невірний індекс");
        }
    }

    public static ITriangle operator ++(ITriangle t) => new ITriangle(t.a + 1, t.b + 1, t.color);

    public static ITriangle operator --(ITriangle t) => new ITriangle(t.a - 1, t.b - 1, t.color);

    public static bool operator true(ITriangle t) => (t.a > 0 && t.b > 0 && 2 * t.a > t.b);

    public static bool operator false(ITriangle t) => !(t.a > 0 && t.b > 0 && 2 * t.a > t.b);

    public static ITriangle operator *(ITriangle t, double scalar) => new ITriangle(t.a * scalar, t.b * scalar, t.color);

    public static implicit operator string(ITriangle t) => $"{t.a};{t.b};{t.color}";

    public static implicit operator ITriangle(string s)
    {
        var parts = s.Split(';');
        return new ITriangle(double.Parse(parts[0]), double.Parse(parts[1]), parts[2]);
    }

    public void Print() => Console.WriteLine($"Трикутник: a={a}, b={b}, колір={color}");
}

class Program1
{
    static void Main()
    {
        ITriangle t1 = new ITriangle(5, 6, "Червоний");
        t1.Print();

        t1++;
        t1.Print();

        t1 = t1 * 2;
        t1.Print();

        if (t1) Console.WriteLine("Трикутник існує");
        else Console.WriteLine("Трикутник не існує");

        string s = t1;
        Console.WriteLine($"У рядковому вигляді: {s}");
    }
}