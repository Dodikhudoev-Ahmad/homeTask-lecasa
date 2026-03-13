using System;

namespace HomeTask
{
    public class Car
    {
        public string Make = "";
        public string Model = string.Empty;
        public int Year;
        public double Mileage;
        public double Fuel;
        public Car ( string Make, string Model, int age )
        {
            this.Make = Make;
            this.Model = Model;
            this.Year = age;
        }
        public void Drive( double miles )
        {
            double Fuel = miles * 0.1;
            if ( Fuel < miles )
            {
                System.Console.WriteLine( " Fuel is not enouph " );
            }
            else
            {
                System.Console.WriteLine( "Lets move toward" );
            }
        }
        public void AddFuel( double gallons )
        {
            Fuel += gallons;
        }

    }
}
