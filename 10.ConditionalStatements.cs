using System;
class ConditionalStatements
{
        static void Main()
    {
     
            // operatos
            // if statemnt else if statement  else statement 

            bool result = (10 < 20);

            string bankName = "ICICI";

            if (bankName == "HDFC")
            {
                Console.WriteLine("MY Password is MadanHDFC!1234");
            }
            else if (bankName == "Axis")
            {
                Console.WriteLine("MY Password is MadanAxi!1234");
            }
            else if (bankName == "SBI")
            {
                Console.WriteLine("MY Password is MadanSBI!1234");
            }
            else
            {
                Console.WriteLine("You do't have permission to see the password");
            }





            //Switch ..... case




            //switch...case .. assume your swith board in your home...
            // executes the staments based on the case


            string switchKey = "tvKey";  // value

            switch (switchKey)
            {
                //we will prepare the cases
                case "MobilePhoneChargerKey":
                    Console.WriteLine("You switched phone charger");
                    break;
                case "tvKey":
                    Console.WriteLine("You switched TV");
                    break;
                case "fanKey":
                    Console.WriteLine("You switched the fan");
                    break;
                default:
                    Console.WriteLine("No key is available");
                    break;
            }


        //ternary operator//
        int age = 20;
        string result2 = (age >= 18) ? "Eligible to vote" : "not eligible to vote";
        Console.WriteLine(result2);

        }
    }

