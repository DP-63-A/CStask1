using System;
using System.Linq;
using NUnit.Framework;
using VectorDemo;

namespace VectorDemoTest;
public class VectorTest
{
    [Test]
    public void Vector_CostructorDefault_Correct()
    {
        var v = new Vector();
        int actualSize = v.Length;
        Assert.True(actualSize == 3, $"Constructor Vector() or Length Property dos not work correct");
    }

    [TestCase(new double[] { 1.0, 0.0, 0.0 })]
    [TestCase(new double[] { 1.0, 0.0, 0.0 })]
    [TestCase(new double[] { 1.0, 2.0, 3.0 })]
    public void Vector_CostructorFromArrayAndArrayGetRef_Correct(double[] v1)
    {
        var v = new Vector(v1);
        var actualResult = v.GetArrayRef;
        Assert.True(actualResult.SequenceEqual(v1), message: $"Constructor Vector(double[] ) or GetArrayRef Property dos not work correct");
    }

    [TestCase(new double[] { 1.0, 0.0, 0.0 }, 3)]
    [TestCase(new double[] { 1.0, 0.0, 1.0, 0.0 }, 4)]
    [TestCase(new double[] { 1.0, 2.0, 3.0, 4.0, 5.0 }, 5)]
    public void Vector_CountGet_Correct(double[] a1, int expected)
    {
        var v = new Vector(a1);
        var actualResult = v.Length;
        Assert.True(actualResult == expected, message: $"Properties 'Count'  return incorrect value {actualResult} (expected: {expected})");
    }

    [TestCase(new double[] { 1.0, 0.0, 0.0 }, "(1;0;0)")]
    [TestCase(new double[] { 1.0, 0.0, 1.0, 0.0 }, "(1;0;1;0)")]
    [TestCase(new double[] { 1.0, 2.0, 3.0, 4.0, 5.0 }, "(1;2;3;4;5)")]
    public void Vector_ToString_Correct(double[] a1, string expected)
    {
        var v = new Vector(a1);
        var actualResult = v.ToString();
        Assert.True(actualResult == expected, $"Method 'ToString()'  does not work properly. Returned {actualResult} (Expected: {expected})");
    }

    [TestCase(new double[] { 1.0, 0.0, 0.0 }, new double[] { 1.0, 0.0, 0.0 }, 1.0)]
    [TestCase(new double[] { 1.0, 0.0, 0.0 }, new double[] { 0.0, 1.0, 0.0 }, 0.0)]
    [TestCase(new double[] { 1.0, 2.0, 3.0 }, new double[] { 10.0, 20.0, 30.0 }, 140.0)]
    public void Vector_ScalarValue_Correct(double[] a1, double[] a2, double expected)
    {
        var v1 = new VectorDemo.Vector(a1);
        var v2 = new VectorDemo.Vector(a2);
        var actualResult = v1.Scalar(v2);
        Assert.True(actualResult == expected, $"Method 'Scalar'  return incorrect value {actualResult} (expected: {expected})");
    }

    [TestCase(new double[] { 1.0, 0.0, 0.0 }, new double[] { 1.0, 0.0, 0.0 }, new double[] { 2.0, 0.0, 0.0 })]
    [TestCase(new double[] { 1.0, 0.0, 0.0 }, new double[] { 0.0, 1.0, 0.0 }, new double[] { 1.0, 1.0, 0.0 })]
    [TestCase(new double[] { 1.0, 2.0, 3.0 }, new double[] { 10.0, 20.0, 30.0 }, new double[] { 11.0, 22.0, 33.0 })]
    [TestCase(new double[] { -1.0, 2.0 },    new double[] { 10.0, -20.0 },  new double[] { 9.0, -18.0 })]
    [TestCase(new double[] { 1.0, 2.0, 3.0, 4.0 }, new double[] { -10.0, 20.0, -30.0, 40.0 }, new double[] { -9.0, 22.0, -27.0, 44.0 })]
    public void Vector_AdditionMethod_Correct(double[] a1, double[] a2, double[] expected)
    {
        var v1 = new VectorDemo.Vector(a1);
        var v2 = new VectorDemo.Vector(a2);
        var actualResult = v1.Add(v2);
        Assert.True(expected.SequenceEqual(actualResult.GetArrayRef), $"Method 'Add'  return incorrect value actualResult (expected: expected)");
    }

    [TestCase(new double[] { 1.0, 0.0, 0.0 }, new double[] { 1.0, 0.0, 0.0 }, new double[] { 0.0, 0.0, 0.0 })]
    [TestCase(new double[] { 1.0, 0.0, 0.0 }, new double[] { 0.0, 1.0, 0.0 }, new double[] { 1.0, -1.0, 0.0 })]
    [TestCase(new double[] { 1.0, 2.0, 3.0 }, new double[] { 10.0, 20.0, 30.0 }, new double[] { -9.0, -18.0, -27.0 })]
    [TestCase(new double[] { -1.0, 2.0 },    new double[] { 10.0, -20.0 },  new double[] { -11.0, 22.0 })]
    [TestCase(new double[] { 1.0, 2.0, 3.0, 4.0 }, new double[] { -10.0, 20.0, -30.0, 40.0 }, new double[] { 11.0, -18.0, 33.0, -36.0 })]
    public void Vector_SubtructionMethod_Correct(double[] a1, double[] a2, double[] expected)
    {
        var v1 = new VectorDemo.Vector(a1);
        var v2 = new VectorDemo.Vector(a2);
        var actualResult = v1.Sub(v2);
        Assert.True(expected.SequenceEqual(actualResult.GetArrayRef), message: $"Method 'Sub'  return incorrect value actualResult (expected: expected)");
    }

    [TestCase(new double[] { 1.0, 0.0, 0.0 }, 1, new double[] { 1.0, 0.0, 0.0 })]
    [TestCase(new double[] { 1.0, 0.0, 0.0 }, 2, new double[] { 2.0, 0.0, 0.0 })]
    [TestCase(new double[] { 1.0, 2.0, 3.0 }, 3, new double[] { 3.0, 6.0, 9.0 })]
    [TestCase(new double[] { 1.0, 2.0, 3.0 }, -1, new double[] { -1.0, -2.0, -3.0 })]
    [TestCase(new double[] { 1.0, 2.0, 3.0 }, 0, new double[] { 0.0, 0.0, 0.0 })]
    [TestCase(new double[] { 1.0, 2.0, 3.0 }, -10, new double[] { -10.0, -20.0, -30.0 })]
    public void Vector_OperatorVectorMultConst_Correct(double[] a1, double c, double[] expected)
    {
        var v1 = new VectorDemo.Vector(a1);
        var actualResult = v1 * c;
        Assert.True(expected.SequenceEqual(actualResult.GetArrayRef), $"Method 'Scalar'  return incorrect value {actualResult} (expected: {expected})");
    }

    [TestCase(new double[] { 1.0, 0.0, 0.0 }, 1, new double[] { 1.0, 0.0, 0.0 })]
    [TestCase(new double[] { 1.0, 0.0, 0.0 }, 2, new double[] { 2.0, 0.0, 0.0 })]
    [TestCase(new double[] { 1.0, 2.0, 3.0 }, 3, new double[] { 3.0, 6.0, 9.0 })]
    [TestCase(new double[] { 1.0, 2.0, 3.0 }, -1, new double[] { -1.0, -2.0, -3.0 })]
    [TestCase(new double[] { 1.0, 2.0, 3.0 }, 0, new double[] { 0.0, 0.0, 0.0 })]
    [TestCase(new double[] { 1.0, 2.0, 3.0 }, -10, new double[] { -10.0, -20.0, -30.0 })]
    public void Vector_OperatorConstMultVector_Correct(double[] a1, double c, double[] expected)
    {
        var v1 = new VectorDemo.Vector(a1);
        var actualResult = c * v1;
        Assert.True(expected.SequenceEqual(actualResult.GetArrayRef), $"Method 'Scalar'  return incorrect value {actualResult} (expected: {expected})");
    }

    [TestCase(new double[] { 1.0, 0.0 }, new double[] { 1.0, 0.0, 0.0 })]
    [TestCase(new double[] { 1.0, 0.0, 0.0 }, new double[] { 0.0, 1.0, 0.0, 4.4 })]
    [TestCase(new double[] { 1.0, 2.0, 3.0, 6.6 }, new double[] { 10.0, 20.0, 30.0, 7.7, 8.8 })]
    public void Vector_ScalarValue_Incorrect(double[] a1, double[] a2)
    {
        var v1 = new VectorDemo.Vector(a1);
        var v2 = new VectorDemo.Vector(a2);
        var someException = Assert.Throws<InvalidOperationException>(() => v1.Scalar(v2), string.Empty);
    }

    [TestCase(new double[] { 1.0, 0.0 }, new double[] { 1.0, 0.0, 0.0 })]
    [TestCase(new double[] { 1.0, 0.0, 0.0 }, new double[] { 0.0, 1.0, 0.0, 4.4 })]
    [TestCase(new double[] { 1.0, 2.0, 3.0, 6.6 }, new double[] { 10.0, 20.0, 30.0, 7.7, 8.8 })]
    public void Vector_Addition_Incorrect(double[] a1, double[] a2)
    {
        var v1 = new VectorDemo.Vector(a1);
        var v2 = new VectorDemo.Vector(a2);
        var someException = Assert.Throws<InvalidOperationException>(() => v1.Add(v2));
    }

    [TestCase(new double[] { 1.0, 0.0 }, new double[] { 1.0, 0.0, 0.0 })]
    [TestCase(new double[] { 1.0, 0.0, 0.0 }, new double[] { 0.0, 1.0, 0.0, 4.4 })]
    [TestCase(new double[] { 1.0, 2.0, 3.0, 6.6 }, new double[] { 10.0, 20.0, 30.0, 7.7, 8.8 })]
    public void Vector_Subtruction_Incorrect(double[] a1, double[] a2)
    {
        var v1 = new VectorDemo.Vector(a1);
        var v2 = new VectorDemo.Vector(a2);
        var someException = Assert.Throws<InvalidOperationException>(() => v1.Sub(v2));
    }

/*        [SetUp]
        public void Setup()
        {

        }

        [Test]
        public void Test1()
        {
            Assert.Pass();
        }*/
}