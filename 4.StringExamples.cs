using System;
class StringExamples
{
    static void Main()
    {
        string name = "Sahithi";
        Console.WriteLine("Hello," + name);


        string firstName = "Kasa";
        string lastName = "Sahithi";
        string  fullName = firstName + "" + lastName;
        Console.WriteLine("Full Name:" + fullName);

        string name1 = "Sahithi";//string interpolation//
        int age = 23;
        Console.WriteLine($"My name is {name} and i am {age} Years old");



        string message = "Hello World";
        Console.WriteLine(message.ToUpper());
        Console.WriteLine(message.Replace("World", "C#"));
        Console.WriteLine(message.Length);
        Console.WriteLine(message.Contains("World"));


        string text = "He said,\"C# is awesome!\"";
        Console.WriteLine(text);


        string coursename = "Csharp";

        Console.WriteLine(coursename);

        string uCourseName = "\"Csharp\"";
        Console.WriteLine(uCourseName);

        string lStatus = "one. \n two. \n three";
        Console.WriteLine(lStatus);

        string myProjectPath = "D:\\Csharp_Nov\\MyFirstConsoleApp";
        Console.WriteLine(myProjectPath);

        string myProjectPath1 = @"D:\Csharp_Nov\MyFirstConsoleApp";
        Console.WriteLine(myProjectPath1);

        string sName = "Mery";
        int age1 = 15;

        //string interpolaiton technique
        string studentDetails = $"Student name : {sName} , Student age : {age1} ";
        Console.WriteLine(studentDetails);

        //${ }


    }
}


    
