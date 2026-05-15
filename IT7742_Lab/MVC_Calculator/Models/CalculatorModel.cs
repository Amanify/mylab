using System;

namespace MVC_Calculator.Models
{
    // ===============================================================
    // MODEL
    // Holds only the BUSINESS LOGIC (calculations).
    // Knows nothing about the UI or the Controller.
    // ===============================================================
    public class CalculatorModel
    {
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        public int Subtract(int num1, int num2)
        {
            return num1 - num2;
        }

        public int Multiply(int num1, int num2)
        {
            return num1 * num2;
        }

        public double Divide(int num1, int num2)
        {
            if (num2 == 0)
                throw new DivideByZeroException("Cannot divide by zero.");
            return (double)num1 / num2;
        }
    }
}
