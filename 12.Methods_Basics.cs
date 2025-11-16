using System;

class Methods
{
    static void Main()
    {
        
            AllMethods();
        }     //accessmodifier returntype methodname(parameters){method}


        //Void - Non-return type
        static void TestMethod1()
        {
            Console.WriteLine("Fired !!");
        }

        //Void - Non-return type
        static void TestMethod2()
        {
            Console.WriteLine("One more time Fired !!");
        }


        //Void - Non-return type
        static void AllMethods()
        {
            TestMethod1();
            TestMethod2();
        }

    }





    

