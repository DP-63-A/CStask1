using System;

namespace VectorDemo;
public class Vector
{
    private double[] data;

    public Vector()
    {
        data = new double[3];
    }

    public Vector(int n)
    {
        if (n < 0)
        {
            throw new ArgumentException("Vector cannot be negative");
        }

        data = new double[n];
    }

    public Vector(double[] d)
    {
        ArgumentNullException.ThrowIfNull(d);

        data = new double[d.Length];
        Array.Copy(d, data, d.Length);
    }

    public int Length
    {
        get
        {
            return data.Length;
        }
    }

    public double[] GetArrayRef
    {
        get
        {
            return data;
        }
    }

    public double this[int index]
    {
        get
        {
            return data[index];
        }

        set
        {
            data[index] = value;
        }
    }

    public static Vector operator *(Vector v, double c)
    {
        Vector result = new Vector(v.data.Length);

        for (int i = 0; i < v.data.Length; i++)
        {
            result[i] = v.data[i] * c;
        }

        return result;
    }

    public static Vector operator *(double c, Vector v)
    {
        return v * c;
    }

    public Vector Add(Vector o)
    {
        if (this.data.Length != o.data.Length)
        {
            throw new InvalidOperationException();
        }

        Vector result = new Vector(this.data.Length);
        for (int i = 0; i < data.Length; i++)
        {
            result[i] = this.data[i] + o.data[i];
        }
        return result;
    }

    public Vector Sub(Vector o)
    {
        if (this.data.Length != o.data.Length)
        {
            throw new InvalidOperationException();
        }

        Vector result = new Vector(this.data.Length);
        for (int i = 0; i < data.Length; i++)
        {
            result[i] = this.data[i] - o.data[i];
        }
        return result;
    }

    public double Scalar(Vector o)
    {
        if (this.data.Length != o.data.Length)
        {
            throw new InvalidOperationException();
        }

        double sum = 0;
        for (int i = 0; i < data.Length; i++)
        {
            sum += this.data[i] * o.data[i];
        }
        return sum;
    }

    public override string ToString()
    {
        return $"({string.Join(";", data)})";
    }
}