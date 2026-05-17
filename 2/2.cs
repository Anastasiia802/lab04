using System;

public class VectorDecimal
{
    protected decimal[] ArrayDecimal;
    protected uint num;
    protected int codeError;
    protected static uint num_vec;

    public VectorDecimal()
    {
        num = 1;
        ArrayDecimal = new decimal[1];
        num_vec++;
    }

    public VectorDecimal(uint size)
    {
        num = size;
        ArrayDecimal = new decimal[size];
        num_vec++;
    }

    public VectorDecimal(uint size, decimal initValue)
    {
        num = size;
        ArrayDecimal = new decimal[size];
        for (uint i = 0; i < size; i++) ArrayDecimal[i] = initValue;
        num_vec++;
    }

    ~VectorDecimal() { }

    public void Input()
    {
        for (uint i = 0; i < num; i++)
        {
            Console.Write($"[{i}] = ");
            ArrayDecimal[i] = decimal.Parse(Console.ReadLine());
        }
    }

    public void Print()
    {
        for (uint i = 0; i < num; i++) Console.Write(ArrayDecimal[i] + " ");
        Console.WriteLine();
    }

    public void Assign(decimal value)
    {
        for (uint i = 0; i < num; i++) ArrayDecimal[i] = value;
    }

    public static uint GetNumVec() => num_vec;

    public uint Size => num;

    public int CodeError
    {
        get => codeError;
        set => codeError = value;
    }

    public decimal this[uint i]
    {
        get
        {
            if (i >= num) { codeError = -1; return 0; }
            return ArrayDecimal[i];
        }
        set
        {
            if (i >= num) codeError = -1;
            else ArrayDecimal[i] = value;
        }
    }

    public static VectorDecimal operator ++(VectorDecimal v)
    {
        var res = new VectorDecimal(v.num);
        for (uint i = 0; i < v.num; i++) res[i] = v[i] + 1;
        return res;
    }

    public static VectorDecimal operator --(VectorDecimal v)
    {
        var res = new VectorDecimal(v.num);
        for (uint i = 0; i < v.num; i++) res[i] = v[i] - 1;
        return res;
    }

    public static bool operator true(VectorDecimal v)
    {
        if (v.num == 0) return false;
        foreach (var val in v.ArrayDecimal) if (val != 0) return true;
        return false;
    }

    public static bool operator false(VectorDecimal v)
    {
        if (v.num == 0) return true;
        foreach (var val in v.ArrayDecimal) if (val != 0) return false;
        return true;
    }

    public static bool operator !(VectorDecimal v) => v.num != 0;

    public static VectorDecimal operator ~(VectorDecimal v)
    {
        var res = new VectorDecimal(v.num);
        for (uint i = 0; i < v.num; i++) res[i] = Math.Truncate(v[i]);
        return res;
    }

    public static VectorDecimal operator +(VectorDecimal a, VectorDecimal b)
    {
        var res = new VectorDecimal(Math.Max(a.num, b.num));
        for (uint i = 0; i < res.num; i++) res[i] = (i < a.num ? a[i] : 0) + (i < b.num ? b[i] : 0);
        return res;
    }

    public static VectorDecimal operator +(VectorDecimal a, decimal b)
    {
        var res = new VectorDecimal(a.num);
        for (uint i = 0; i < a.num; i++) res[i] = a[i] + b;
        return res;
    }

    public static VectorDecimal operator *(VectorDecimal a, VectorDecimal b)
    {
        var res = new VectorDecimal(Math.Max(a.num, b.num));
        for (uint i = 0; i < res.num; i++) res[i] = (i < a.num ? a[i] : 1) * (i < b.num ? b[i] : 1);
        return res;
    }

    public static VectorDecimal operator *(VectorDecimal a, decimal b)
    {
        var res = new VectorDecimal(a.num);
        for (uint i = 0; i < a.num; i++) res[i] = a[i] * b;
        return res;
    }

    public static bool operator ==(VectorDecimal a, VectorDecimal b)
    {
        if (a.num != b.num) return false;
        for (uint i = 0; i < a.num; i++) if (a[i] != b[i]) return false;
        return true;
    }

    public static bool operator !=(VectorDecimal a, VectorDecimal b) => !(a == b);
}

class Program2
{
    static void Main()
    {
        VectorDecimal v1 = new VectorDecimal(3, 2.5m);
        VectorDecimal v2 = new VectorDecimal(3, 1.5m);

        Console.Write("Вектор 1: "); v1.Print();
        Console.Write("Вектор 2: "); v2.Print();

        VectorDecimal v3 = v1 + v2;
        Console.Write("v1 + v2 = "); v3.Print();

        VectorDecimal v4 = v1 * 2m;
        Console.Write("v1 * 2 = "); v4.Print();
    }
}