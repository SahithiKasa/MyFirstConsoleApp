using System;
using System.Dynamic;

class Methods_Withparameters
{
    static void Main()
    {
        PrintID(1244);
        string empName = getEmpNameByName("Michael");
        Console.WriteLine(empName);
        getResult("Hyd", "c#");
       
    }


    static void PrintID(int ID)
    {
        Console.WriteLine(ID);
    }

    static string getEmpNameByName(string Name)
    {
        if (Name == "John")
        {
            return "Welcome John";
        }
       
        else
        {
            return "Welcome Michael";
        }
    }



    //var you cannot pass as parameter
    static string getName(dynamic ID)
    {
        return "JOhn";
    }


    //var you cannot pass as parameter
    static dynamic getName1()
    {
        return "JOhn";
    }


    static void getResult(string location, string course)
    {
        Console.WriteLine(location);
        Console.WriteLine(course);
        
        
    }

   




}






