using System;
namespace PCode
{
    class Program
    {
        public void Pattern1()
        {
            for(int i=1; i <= 5; i++)
            {
                for(int j=1;j<=5; j++)
                {
                    int res = (i % 2 == 0) ? 0 : 1;
                    Console.Write(res);
                }
                Console.WriteLine();
            }
        }

        public static void Pattern2()
        {
            for(int i=1; i <= 5; i++)
            {
                for(int j=1; j <= 5; j++)
                {
                    int res = (j % 2 == 0) ? 1 : 0;
                    Console.Write(res);
                }
                Console.WriteLine();
            }
        }

        public static void Pattern3()
        {
            for(int i = 1; i <= 5; i++)
            {
                for(int j = 1; j <= 5; j++)
                {
                    int res=(i==1||j==1||i==5||j==5) ? 1 : 0;
                    Console.Write(res);
                }
                Console.WriteLine();
            }
        }
        public void Pattern4()
        {
            for(int i = 1; i <= 5; i++)
            {
                for(int j = 1; j <= 5; j++)
                {
                    int res = (i == 3 && j == 3) ? 0 : 1;
                    Console.Write(res);
                }
                Console.WriteLine();
            }
        }

        public void Pattern6()
        {
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= 5; j++)
                {
                    int res = (i == 3 || j == 3) ? 0 : 1;
                    Console.Write(res);
                }
                Console.WriteLine();
            }

        }
        public void Pattern7()
        {
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= 5; j++)
                {
                    int res = (i == j || i+j == 6) ? 1 : 0;
                    Console.Write(res);
                }
                Console.WriteLine();
            }

        }
        public void Pattern19()
        {
            for(int i = 1; i <= 5; i++)
            {
                for(int j=1;j <= i; j++)
                {
                    Console.Write(i);
                }
                Console.WriteLine();
            }
        }
        public void Pattern20()
        {
            for(int i = 5; i >= 1; i--)
            {
                for(int j = 1; j <= i; j++)
                {
                    Console.Write(i);
                }
                Console.WriteLine();
            }
        }
        public void Pattern21()
        {
            for (int i = 1; i <= 5; i++)
            {
                for (int j =5; j >= i; j--)
                {
                    Console.Write(i);
                }
                Console.WriteLine();
            }
        }
        public void Pattern22()
        {
            for(int i = 5; i >= 1; i--)
            {
                for(int j = 5; j >= i; j--)
                {
                    Console.Write(i);
                }
                Console.WriteLine();
            }
        }
        public void Pattern23()
        {
            
            for (int i = 1; i <= 5; i++)
            {
                
                for(int j = 1; j <= i; j++)
                {
                    Console.Write(j);
                }

                Console.WriteLine();
            }
        }
        public void Pattern24()
        {
            for(int i = 5; i >= 1; i--)
            {
                for(int j = 1; j <= i; j++)
                {
                    Console.Write(j);
                }
                Console.WriteLine();
            }
        }
        public void Pattern27()
        {
            for (int i = 5; i >= 1; i--)
            {
                for (int j = 5; j >= i; j--)
                {
                    Console.Write(j);
                }
                Console.WriteLine();
            }
        }
        public void Pattern28()
        {
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 5; j >= i; j--)
                {
                    Console.Write(j);
                }
                Console.WriteLine();
            }
        }
        public void Pattern29()
        {
            for (int i = 5; i >= 1; i--)
            {
                for (int j = i; j <= 5; j++)
                {
                    Console.Write(j);
                }
                Console.WriteLine();
            }
        }
        public void Pattern30()
        {
            for (int i = 1; i <= 5; i++)
            {
                for(int j=i; j >= 1; j--)
                {
                    Console.WriteLine();
                }
            }
        }
        public static void Main(string[] args)
        {
            Program p=new Program();
            // p.Pattern1();
            //  Pattern2();
            // Pattern3();
            //p.Pattern4();
            //p.Pattern6();
            //p.Pattern7();
            //p.Pattern19();
            //p.Pattern20();
            //p.Pattern21();
            //p.Pattern22();
            //p.Pattern23();
            //p.Pattern24();
            // p.Pattern27();
            //p.Pattern28();
            p.Pattern29();



        }
    }
}