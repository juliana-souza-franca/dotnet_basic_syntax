using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SintaxesFundamentos.models
{
    public class Person
    {
        public string FullName { get; set; }= string.Empty;
    
        public int Age { get; set; }

        public void ToPresent()
        {
            Console.WriteLine($"Hello, my name is {FullName}, and I am {Age} years old. ");
        }
    }
}