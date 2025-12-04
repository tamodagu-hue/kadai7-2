using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7_2
{
    class Program
    {
        static void Main()
        {
            List <string> bird = new List <string> ();

            bird.Add("crow");
            bird.Add("sparrow");
            bird.Add("swallow");
            bird.Add("pigeon");


            bird.Remove("sparrow");


            bird.RemoveAt(1);


            foreach (string b in bird)
            {
                Console.WriteLine(b);
            }
        }
    }

}
