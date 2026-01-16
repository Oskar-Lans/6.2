using System;

namespace i62
{
    class Program
    {
        static void Main(string[] args)
        {
            int t1= 6, t2 = 5;
            Console.WriteLine(Störst(t1, t2));
        }
        static int Störst(int t1, int t2)
        {
            if(t1 > t2)
                return t1;
            else if(t1 < t2)
                return t2;
            else 
                return t1;
        }
    }
}