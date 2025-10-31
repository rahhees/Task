using System;
using System.Linq;
using System.Collections.Generic;


class Person
{
    public string Name;
    public int Salary;
}

class Program
{
    static void Main()
    {

        List<Person> numbers = new List<Person>
        {
           new Person  {Name="akhil",Salary=1000},
           new Person {Name = "prabhaar",Salary = 50000},
           new Person {Name = "Manoj",Salary =30000}
        };

        var result = numbers.OrderByDescending(n => n.Salary).Skip(1).Take(1);
        

        foreach(var val in result)
        {
            Console.WriteLine(val.Name);
        }
       
    }
}
