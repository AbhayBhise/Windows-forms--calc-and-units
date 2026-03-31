using System;

namespace DesktopAppAssignment.Logic
{
    public static class CalculatorLogic
    {
        /// <summary>
        /// Performs a simple calculation between two operands.
        /// Throws DivideByZeroException if dividing by zero.
        /// </summary>
        public static double Calculate(double operand1, double operand2, string operation)
        {
            switch (operation)
            {
                case "+":
                    return operand1 + operand2;
                case "-":
                    return operand1 - operand2;
                case "*":
                    return operand1 * operand2;
                case "/":
                    if (operand2 == 0)
                    {
                        throw new DivideByZeroException("Cannot divide by zero.");
                    }
                    return operand1 / operand2;
                case "%":
                    if (operand2 == 0)
                    {
                        throw new DivideByZeroException("Cannot find remainder by zero.");
                    }
                    return operand1 % operand2;
                default:
                    throw new InvalidOperationException($"Operation '{operation}' is not supported.");
            }
        }
    }
}
