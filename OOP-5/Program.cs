using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace OOP_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pet pet = new Pet("Фрося", 3);
            pet.Play();
            pet.Rest();
        }
    }
}
