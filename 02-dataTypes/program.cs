// // DataTypes is use to tell C# the kind of information/data we are storing or assigning to 

// string employeeName = "Eunice";
// int employeeAge = 27;
// decimal monthlySalary = 3000.00m; // decimal type is used for financial calculations which is preferred over 
// bool isActive = true;
// char employeeGrade = 'A';
// DateTime joiningDate = DateTime.Now;

// Console.WriteLine(employeeName);
// Console.WriteLine(employeeAge);
// Console.WriteLine(monthlySalary);
// Console.WriteLine(isActive);
// Console.WriteLine(employeeGrade);
// Console.WriteLine(joiningDate);


//--- Getting user Input----
// Console.Write("Enter your name: ");
// string name = Console.ReadLine()!; // the console.Readline method takes the type text/input and return the input as string

// Console.Write("Enter your age: ");
// int age = int.Parse(Console.ReadLine()!); // the int.parse method convert string to interger value(32-bit)

// Console.WriteLine($"Hello {name}, you're {age} years old");

/*
Challenge 1

Write a program that asks the user for:
Name
Age
Monthly salary
Department
Whether they are currently employed

Then print as follows:

Employee Information
--------------------
Name: Eunice
Age: 25
Salary: GHS 5,000.00
Department: Technology
Employed: Yes

As Bonus:
Calculate the annual salary.
*/


 //Solution

// Console.Write("Enter employee name: ");
// string employeeName = Console.ReadLine()!; // the exclamation mark at the end of the readline method indicates that employee name is non-nullable variable and required input from the user

// Console.Write("Enter employee Age: ");
// int employeeAge = int.Parse(Console.ReadLine()!);

// Console.Write("Enter employee monthly Salary: ");
// decimal employeeMonthlySalary = decimal.Parse(Console.ReadLine()!);


// Console.Write("Which department does the employee belongs: ");
// string employeeDepartment = Console.ReadLine()!;

// Console.Write("Is employee still employed (type Yes/No): ");
// string isEmployed = Console.ReadLine()!;

// decimal employeeAnnualSalary = employeeMonthlySalary * 12;

// Console.WriteLine(" ");
// Console.WriteLine("Employee Basic Information");
// Console.WriteLine("---------------------------");

// Console.WriteLine($"Name: {employeeName}");
// Console.WriteLine($"Age: {employeeAge}");
// Console.WriteLine($"Salary: GHS {employeeMonthlySalary}");
// Console.WriteLine($"Department: {employeeDepartment}");
// Console.WriteLine($"Employed: {isEmployed}");
// Console.WriteLine($"Annual Salary: GHS {employeeAnnualSalary}");

// struct datatype
DateTime today;
DateTime dayOne;
today = new DateTime(2026,08,31,0,0,0);
dayOne = today;
Console.WriteLine($"today before: {today}");
dayOne =  new DateTime(2026,07,30,0,7,0);
Console.WriteLine(dayOne);

Console.WriteLine($"today after dayone update: {today}"); // today didn't change because when you assign one value type variable to another, the system performs a bitwise copy of the data.

Product firstP = new Product{price=21.00m};
Product secondP = firstP;

secondP.price = 20.50m;
Console.WriteLine($"first product price: {firstP.price} \n second product price:{secondP.price}"); 

public class Product
{
    public decimal price{get;set;}
    
}
//When you assign one reference variable to another, you are copying the memory address, not the object itself




