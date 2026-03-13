using System;

namespace HomeTask
{
    public class Person
    {
        public string FirstName = string.Empty;
        public string LastName = string.Empty;
        public int age;
        public string Address = string.Empty;

        public void GetFullName( string Name, string Surname )
        {
            Name = FirstName;
            Surname = LastName;
            System.Console.Write("My name is " + LastName + " ");
            System.Console.WriteLine(Name);
        }
        public void GetBirthYear( int BirthYear )
        {
            BirthYear = age;
            System.Console.WriteLine( "My birth year is " + BirthYear);
        }
    }
}
