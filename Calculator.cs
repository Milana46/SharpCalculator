using System;

namespace sharpcalc{

    public class Calculator
    {
        public static double Plus(double a, double b)
        {
            return a + b;
        }

        public static double Minus(double a, double b)
        {
            return a - b;
        }

        public static double Umn(double a, double b)
        {
            return a * b;
        }

        public static double Devide(double a, double b)
        {
            if (b == 0)
            {
                throw DivideByZeroException("Деление на ноль невозможно!");
            }
            return a / b;
        }

        private static Exception DivideByZeroException(string v)
        {
            throw new NotImplementedException();
        }
    }
}
