using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SintaxesFundamentos.models
{
    public class Calculator
    {
        public void Sum(int x, int y)
        {
            Console.WriteLine($"{x} + {y} = {x + y}");
        }

        public void Subtract(int x, int y)
        {
            Console.WriteLine($"{x} - {y} = {x - y}");
        }

        public void Multiply(int x, int y)
        {
            Console.WriteLine($"{x} x {y} = {x * y}");
        }

        public void Divide(int x, int y)
        {
            Console.WriteLine($"{x} / {y} = {x / y}");
        }

        public void Potency(int x, int y)
        {
            double power = Math.Pow(x, y);
            Console.WriteLine($"{x} ^ {y} = {power}");
        }

        public void Sine(double angle)
        {
            double radian = angle * Math.PI / 180;
            double sine = Math.Sin(radian);
            Console.WriteLine($" Seno de {angle}° = {Math.Round(sine, 4)}");
        }

        public void Cosine(double angle)
        {
            double radian = angle * Math.PI / 180;
            double cosine = Math.Cos(radian);
            Console.WriteLine($" Coseno de {angle}° = {Math.Round(cosine, 4)}");
        }

        public void Tangent(double angle)
        {
            double radian = angle * Math.PI / 180;
            double tangent = Math.Tan(radian);
            Console.WriteLine($" Tangente de {angle}° = {Math.Round(tangent, 4)}");
        }
        
          public void SquareRoot(double x)
        {
    
            double root = Math.Sqrt(x);
            Console.WriteLine($" A raiz quadrada de {x} = {root}");
        }

    }
}