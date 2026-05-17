using System;

public class DecimalMatrix
{
    protected decimal[,] DCArray;
    protected uint n, m;
    protected int codeError;
    protected static int num_mf;

    public DecimalMatrix()
    {
        n = 1; m = 1;
        DCArray = new decimal[1, 1];
        num_mf++;
    }

    public DecimalMatrix(uint n, uint m)
    {
        this.n = n; this.m = m;
        DCArray = new decimal[n, m];
        num_mf++;
    }

    public DecimalMatrix(uint n, uint m, decimal initValue)
    {
        this.n = n; this.m = m;
        DCArray = new decimal[n, m];
        for (uint i = 0; i < n; i++)
            for (uint j = 0; j < m; j++)
                DCArray[i, j] = initValue;
        num_mf++;
    }

    ~DecimalMatrix() { }

    public void Input()
    {
        for (uint i = 0; i < n; i++)
            for (uint j = 0; j < m; j++)
            {
                Console.Write($"[{i},{j}] = ");
                DCArray[i, j] = decimal.Parse(Console.ReadLine());
            }
    }

    public void Print()
    {
        for (uint i = 0; i < n; i++)
        {
            for (uint j = 0; j < m; j++) Console.Write(DCArray[i, j] + "\t");
            Console.WriteLine();
        }
    }

    public void Assign(decimal value)
    {
        for (uint i = 0; i < n; i++)
            for (uint j = 0; j < m; j++)
                DCArray[i, j] = value;
    }

    public static int GetNumMF() => num_mf;

    public uint Rows => n;

    public uint Cols => m;

    public int CodeError
    {
        get => codeError;
        set => codeError = value;
    }

    public decimal this[uint i, uint j]
    {
        get
        {
            if (i >= n || j >= m) { codeError = -1; return 0; }
            return DCArray[i, j];
        }
        set
        {
            if (i >= n || j >= m) codeError = -1;
            else DCArray[i, j] = value;
        }
    }

    public static DecimalMatrix operator +(DecimalMatrix a, DecimalMatrix b)
    {
        var res = new DecimalMatrix(a.n, a.m);
        for (uint i = 0; i < a.n; i++)
            for (uint j = 0; j < a.m; j++)
                res[i, j] = a[i, j] + (i < b.n && j < b.m ? b[i, j] : 0);
        return res;
    }

    public static DecimalMatrix operator +(DecimalMatrix a, decimal b)
    {
        var res = new DecimalMatrix(a.n, a.m);
        for (uint i = 0; i < a.n; i++)
            for (uint j = 0; j < a.m; j++)
                res[i, j] = a[i, j] + b;
        return res;
    }

    public static DecimalMatrix operator *(DecimalMatrix a, decimal b)
    {
        var res = new DecimalMatrix(a.n, a.m);
        for (uint i = 0; i < a.n; i++)
            for (uint j = 0; j < a.m; j++)
                res[i, j] = a[i, j] * b;
        return res;
    }

    public static bool operator ==(DecimalMatrix a, DecimalMatrix b)
    {
        if (a.n != b.n || a.m != b.m) return false;
        for (uint i = 0; i < a.n; i++)
            for (uint j = 0; j < a.m; j++)
                if (a[i, j] != b[i, j]) return false;
        return true;
    }

    public static bool operator !=(DecimalMatrix a, DecimalMatrix b) => !(a == b);
}

class Program4
{
    static void Main()
    {
        DecimalMatrix m1 = new DecimalMatrix(2, 2, 3m);
        DecimalMatrix m2 = new DecimalMatrix(2, 2, 2m);

        Console.WriteLine("Матриця 1:");
        m1.Print();

        Console.WriteLine("Матриця 2:");
        m2.Print();

        DecimalMatrix m3 = m1 + m2;
        Console.WriteLine("m1 + m2:");
        m3.Print();

        DecimalMatrix m4 = m1 * 5m;
        Console.WriteLine("m1 * 5:");
        m4.Print();
    }
}