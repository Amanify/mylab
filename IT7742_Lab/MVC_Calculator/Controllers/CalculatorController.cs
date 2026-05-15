using System;
using MVC_Calculator.Models;

namespace MVC_Calculator.Controllers
{
    // ===============================================================
    // CONTROLLER
    // Bridge between the View (Form) and the Model.
    // It takes raw input from the View, asks the Model to process it,
    // and returns a result back to the View.
    // ===============================================================
    public class CalculatorController
    {
        private readonly CalculatorModel _model;

        public CalculatorController()
        {
            _model = new CalculatorModel();
        }

        // Parses string input from the View safely
        private (int, int) ParseInputs(string input1, string input2)
        {
            if (!int.TryParse(input1, out int num1))
                throw new FormatException("First number is invalid.");
            if (!int.TryParse(input2, out int num2))
                throw new FormatException("Second number is invalid.");
            return (num1, num2);
        }

        public string Add(string input1, string input2)
        {
            var (a, b) = ParseInputs(input1, input2);
            return _model.Add(a, b).ToString();
        }

        public string Subtract(string input1, string input2)
        {
            var (a, b) = ParseInputs(input1, input2);
            return _model.Subtract(a, b).ToString();
        }

        public string Multiply(string input1, string input2)
        {
            var (a, b) = ParseInputs(input1, input2);
            return _model.Multiply(a, b).ToString();
        }

        public string Divide(string input1, string input2)
        {
            var (a, b) = ParseInputs(input1, input2);
            return _model.Divide(a, b).ToString("F2");
        }
    }
}
