using System;
class ConsoleReadLineDemo
{
    static void Main()
    {
        Console.WriteLine("Enter your name:");
        string name = Console.ReadLine();
        Console.WriteLine("Hello," + name + "!");

        //Read numbewrs and converting them//

        Console.WriteLine("Enter your age:");
        string ageText = Console.ReadLine();
        int age = Convert.ToInt32(ageText);   //string->int conversion//
        Console.WriteLine($"Next year you will be {age + 1} years old.");


        Console.WriteLine("Please enter your name?");
        string name1 = Console.ReadLine();
        Console.WriteLine($"You have entered the vlaue is {name1}");


        Console.WriteLine("Enter your password ?");
        string password = Console.ReadLine(); ;

        Console.WriteLine("Enter your Confirm password ?");
        string confirmpassword = Console.ReadLine();

        bool isEqual = password.Equals(confirmpassword);
        Console.WriteLine($"your password and confirm password is {isEqual}");


       string age1 = "20";
        int cage = int.Parse(age1);   // Here 20 will become int


        Console.WriteLine("Your location PInCode");
        int pincode = int.Parse(Console.ReadLine());   // 560034 //int 
        Console.WriteLine(pincode);

        Console.WriteLine("Your Gender");
        char bGender = char.Parse(Console.ReadLine());   // 560034 //int 
        Console.WriteLine(bGender);


        string allData = string.Format("All the values Gender {0} Location {1}", bGender, pincode);
        Console.WriteLine(allData);


        //Input value -- caputre by using readline... compiler reading your value...


        //Generally input value type accepts the string , not bool , char , decimal , dounble , not even int



        //< , > , == , <= , >= , !


    }
}


    

