using HomeTask;

// Person person = new Person
// {
//     FirstName = "Ahmad",
//     LastName = "Dodikhudoev",
//     age = 2006,
//     Address = "Dushanbe"
// };

// person.GetFullName(person.FirstName,person.LastName);
// person.GetBirthYear(person.age);



// Rectangle rectangle = new Rectangle
// {
//     Width = 5,
//     Height = 7
// };
// rectangle.Area();



// Creating a Car object
Car myCar = new Car("Toyota", "Camry", 2022);

// Printing initial information
Console.WriteLine($"Make: {myCar.Make}");
Console.WriteLine($"Model: {myCar.Model}");
Console.WriteLine($"Year: {myCar.Year}");
Console.WriteLine($"Mileage: {myCar.Mileage} miles");
Console.WriteLine($"Fuel level: {myCar.Fuel} gallons");

// Driving the car
myCar.Drive(1);

// Adding fuel
myCar.AddFuel(100);

// Printing updated information
Console.WriteLine($"\nAfter the trip and refueling:");
Console.WriteLine($"Mileage: {myCar.Mileage} miles");
Console.WriteLine($"Fuel level: {myCar.Fuel} gallons");


