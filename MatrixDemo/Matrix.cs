using System;
using System.Data;
using System.Text;
using VectorDemo;

namespace MatrixDemo;
public class Matrix
{
    private double[,] data;

    public Matrix()
    {
        data = new double[3, 3];
    }

    public Matrix(int r, int c)
    {
        data = new double[r, c];

    }

    public Matrix(double[,] data)
    {
        int r = data.GetLength(0);
        int c = data.GetLength(1);
        this.data = new double[r, c];
        Array.Copy(data, this.data, data.Length);
    }

    public double[,] GetArrayRef
    {
        get
        {
            return data;
        }
    }

    public int Row
    {
        get
        {
            return data.GetLength(0);
        }
    }

    public int Col
    {
        get
        {
            return data.GetLength(1);
        }
    }

    public static Matrix operator *(Matrix m1, double c)
    {
        int r = m1.data.GetLength(0);
        int col = m1.data.GetLength(1);

        Matrix result = new Matrix(r, col);

        for (int i = 0; i < r; i++)
        {
            for (int j = 0; j < col; j++)
            {
                result.data[i, j] = m1.data[i, j] * c;
            }
        }
        return result;
    }

    public static Matrix operator *(double c, Matrix m1)
    {
        int r = m1.data.GetLength(0);
        int col = m1.data.GetLength(1);

        Matrix result = new Matrix(r, col);

        for (int i = 0; i < r; i++)
        {
            for (int j = 0; j < col; j++)
            {
                result.data[i, j] = c * m1.data[i, j];
            }
        }
        return result;
    }

    public static Matrix operator *(Matrix m1, Matrix m2)
    {
        int r1 = m1.data.GetLength(0);
        int c1 = m1.data.GetLength(1);
        int r2 = m2.data.GetLength(0);
        int c2 = m2.data.GetLength(1);

        if (c1 != r2)
        {
            throw new InvalidOperationException("Number of columns of the 1st matrice must be equal to number of rows of the 2nd one");
        }

        Matrix result = new Matrix(r1, c2);

        for (int i = 0; i < r1; i++)
        {
            for (int j = 0; j < c2; j++)
            {
                double sum = 0;
                for (int k = 0; k < c1; k++)
                {
                    sum += m1.data[i, k] * m2.data[k, j];
                }

                result.data[i, j] = sum;
            }
        }

        return result;
    }

    public static Matrix operator +(Matrix m1, Matrix m2)
    {
        int r1 = m1.data.GetLength(0);
        int c1 = m1.data.GetLength(1);
        int r2 = m2.data.GetLength(0);
        int c2 = m2.data.GetLength(1);

        if (r1 != r2 || c1 != c2)
        {
            throw new InvalidOperationException("Matrices cannot have different size");
        }

        Matrix result = new Matrix(r1, c1);

        for (int i = 0; i < r1; i++)
        {
            for (int j = 0; j < c1; j++)
            {
                result.data[i, j] = m1.data[i, j] + m2.data[i, j];
            }
        }
        return result;
    }

    public static Matrix operator -(Matrix m1, Matrix m2)
    {
        int r1 = m1.data.GetLength(0);
        int c1 = m1.data.GetLength(1);
        int r2 = m2.data.GetLength(0);
        int c2 = m2.data.GetLength(1);

        if (r1 != r2 || c1 != c2)
        {
            throw new InvalidOperationException("Matrices cannot have different size");
        }

        Matrix result = new Matrix(r1, c1);

        for (int i = 0; i < r1; i++)
        {
            for (int j = 0; j < c1; j++)
            {
                result.data[i, j] = m1.data[i, j] - m2.data[i, j];
            }
        }
        return result;
    }

    public static Vector operator *(Matrix m1, Vector v1)
    {
        int r = m1.data.GetLength(0);
        int c = m1.data.GetLength(1);
        int l = v1.Length;

        if (c != l)
        {
            throw new InvalidOperationException("Number of columns in a matrice must be equal to vector length");
        }

        Vector result = new Vector(r);

        for (int i = 0; i < r; i++)
        {
            double sum = 0;
            for (int j = 0; j < c; j++)
            {
                sum += m1.data[i, j] * v1[j];
            }

            result[i] = sum;
        }

        return result;
    }

    public static Vector operator *(Vector v1, Matrix m1)
    {
        int r = m1.data.GetLength(0);
        int c = m1.data.GetLength(1);
        int l = v1.Length;

        if (l != r)
            throw new InvalidOperationException("Number of rows in a matrice must be equal to vector length");

        Vector result = new Vector(c);

        for (int j = 0; j < c; j++)
        {
            double sum = 0;
            for (int i = 0; i < r; i++)
            {
                sum += v1[i] * m1.data[i, j];
            }

            result[j] = sum;
        }

        return result;
    }

    public override bool Equals(object obj)
    {
        if ((obj == null) || !this.GetType().Equals(obj.GetType()))
        {
            return false;
        }

        Matrix m = (Matrix)obj;
        if (this.Row != m.Row || this.Col != m.Col)
        {
            return false;
        }

        for (int i = 0; i < this.Row; ++i)
        {
            for (int j = 0; j < this.Col; ++j)
            {
                if (this.data[i, j] != m.data[i, j])
                {
                    return false;
                }
            }
        }

        return true;
    }

    public override string ToString()
    {
        return $"({string.Join(";", data)})";
    }
}