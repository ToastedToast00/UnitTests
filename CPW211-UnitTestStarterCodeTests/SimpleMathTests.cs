using Microsoft.VisualStudio.TestTools.UnitTesting;
using CPW211_UnitTestStarterCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPW211_UnitTestStarterCode.Tests;

[TestClass()]
public class SimpleMathTests
{
    [TestMethod()]
    [DataRow(5, 10)]
    [DataRow(0, 100)]
    [DataRow(-1, -10)]
    [DataRow(0, -0)]
    public void Add_TwoNumbers_ReturnsSum(double num1, double num2)
    {
        // Use the DataRow values to test the Add method
        Assert.Fail();
    }

    [TestMethod]
    public void Multiply_TwoNumbers_ReturnsProduct()
    {
        // Use a few pairs of values to test the Multiply method
        Assert.Fail();
    }

    [TestMethod]
    public void Divide_DenominatorZero_ThrowsArgumentException()
    {
        // Divide by zero should throw an argument exception with a message
        // "Denominator cannot be zero"
        Assert.Fail();
    }

    // TODO: Add a new test to test the Divide method with two valid numbers
    [TestMethod]
    [DataRow(10, 2)]
    [DataRow(-20, 4)]
    [DataRow(5.5, 2.2)]
    public void Divide_ValidNumbers_ReturnsQuotient(double numerator, double denominator)
    {
        double expected = numerator / denominator;
        double actual = SimpleMath.Divide(numerator, denominator);
        Assert.AreEqual(expected, actual, 0.0001); // Allowing small tolerance for floating-point
    }

    // TODO: Add a new test to test the subtract method with two valid numbers
    [TestMethod]
    [DataRow(10, 5)]
    [DataRow(-3, -7)]
    [DataRow(0, 100)]
    public void Subtract_ValidNumbers_ReturnsDifference(double num1, double num2)
    {
        double expected = num1 - num2;
        double actual = SimpleMath.Subtract(num1, num2);
        Assert.AreEqual(expected, actual);
    }
}