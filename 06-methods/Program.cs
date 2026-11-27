// Methods encapsulate reusable blocks of code(eg. defining business logic, performing calculations, etc.)
// Syntax:
// returnType MethodName(parameters)
// {
//     // Method body
//     return value; // if returnType is not void
// }

// static void showMessage() // Method definition; static means it belongs to the class rather than an instance and void means it does not return a value
// {
//     Console.WriteLine("Hello from the method!");
//     Console.WriteLine("Get started with C# Methods");
// }
// // Calling the method
// showMessage();

// Methods can also have parameters and return values
/*static void showMessageWithName(string name) // Method with a parameter
{
    Console.WriteLine($"Hello, {name}!");
}

showMessageWithName("Eunice"); //paremeter passed to method when calling it is called an argument
//showMessageWithName(); // This will cause a compile-time error because the method expects an argument
*/

// parameter handling mechanisms

//1. Pass-by-value: The default mechanism in C#. A copy of the argument is passed to the method.Changes made to the parameter inside the method do not affect the original argument.
Console.WriteLine("...... Pass-by-value example ......");
static void YearlyEmployeeHeadcount(int Headcount)
{
    Headcount++;
    Console.WriteLine($"Inside method: {Headcount}");
}

int currentHeadcount = 5;
YearlyEmployeeHeadcount(currentHeadcount);
Console.WriteLine($"Outside method: {currentHeadcount}"); // currentHeadcount remains 5


//2. Pass-by-reference: Allows a method to modify the original argument by passing a reference to it.
//ref keyword is used to pass the argument by reference
Console.WriteLine("...... Pass-by-reference example ......");
static int YearlyEmployeeHeadcountRef(ref int headcount)
{
    headcount ++;
    return headcount;
}

YearlyEmployeeHeadcountRef(ref currentHeadcount);
Console.WriteLine($"Outside method: {currentHeadcount}"); // currentHeadcount is now 6

//out keyword is used to pass an argument by reference, similar to ref, but it is intended for output purposes. The called method must assign a value to the out parameter before returning.
Console.WriteLine("...... Out parameter example ......");
static void GetExitedEmployees(out bool hasExited, out int totalExitedEmployees)
{
    hasExited = true; // Must assign a value before returning
    totalExitedEmployees = 10; // Must assign a value before returning
}

GetExitedEmployees(out bool hasExited, out int totalExitedEmployees);
Console.WriteLine($"Outside method: {totalExitedEmployees}");
Console.WriteLine($"Outside method: {hasExited}");

//how is the out useful in applications:
// It allows methods to return multiple values without using complex data structures like tuples or custom classes.
// For example, in business applications, you might want to get both the status and the result of an operation.

//3.Optional parameters: Allow methods to have parameters with default values. If an argument is not provided for an optional parameter, the default value is used.
Console.WriteLine("...... Optional parameter example ......");
static void DisplayEmployeeInfo(string name, int age = 30, DateOnly? joiningDate = null)
{
    Console.WriteLine($"Name: {name}, Age: {age}, Joining Date: {joiningDate?.ToString() ?? "N/A"}");
}

DisplayEmployeeInfo("Eunice"); // Uses default age 30 and default joining date
DisplayEmployeeInfo("John", 25); // Overrides default age with 25 and uses default joining date
DisplayEmployeeInfo("Alice", 28, DateOnly.Parse("2020-05-15")); // Overrides default age and joining date

// what's the difference between int age=30 and int? age used as an optional parameter?
// int age=30 means the parameter has a default value of 30 and cannot be null.
// int? age means the parameter is nullable and can either have a value or be null.

//4. Named arguments: Allow you to specify arguments by parameter name, making the code more readable and allowing you to pass arguments in any order.
Console.WriteLine("...... Named arguments example ......");
static void DisplayProjectInfo(string projectName, int durationInMonths, string manager)
{
    Console.WriteLine($"Project: {projectName}, Duration: {durationInMonths} months, Manager: {manager}");
}

DisplayProjectInfo(projectName: "Project A", durationInMonths: 12, manager: "Eunice");
DisplayProjectInfo(manager: "John", projectName: "Project B", durationInMonths: 6); // Arguments can be passed in any order using named arguments

// what's the benefit of named arguments?
// Named arguments improve code readability and allow you to pass arguments in any order, which is especially useful when a method has many parameters.


//5. Params keyword: Allows a method to accept a variable number of arguments as an array.
Console.WriteLine("...... Params keyword example ......");
static string DisplayEmployeeSkills(params string[] skills)
{
    return "Employee skills: " + string.Join(", ", skills);
}
// what's the benefit of params keyword in real applications?
// The params keyword allows you to pass a variable number of arguments to a method without explicitly creating an array, making the method more flexible and easier to use in scenarios where the number of inputs can vary.

Console.WriteLine(DisplayEmployeeSkills("C#", "SQL", "Azure"));
Console.WriteLine(DisplayEmployeeSkills("JavaScript", "React"));

// In real applications, the params keyword is useful for methods that need to handle a flexible number of inputs, such as logging messages, processing a list of items, or aggregating data from multiple sources.

//Parameters and Refrence Types(list<Y> or Object)
Console.WriteLine("...... Parameters and Reference Types example ......");
static void UpdateEmployeeList(List<String> employees)
{
    employees.Add("new employee");
}

var employeeList = new List<string> { "Eunice", "John" };
UpdateEmployeeList(employeeList);
Console.WriteLine("Updated Employee List: " + string.Join(", ", employeeList));
// In this example, the list is a reference type, so changes made inside the method affect the original list outside the method.

static void UpdateEmployeelist(ref List<string> employees)
{
   employees = new List<string>();
}

var employeeList2 = new List<string> { "Eunice", "somebody" };
UpdateEmployeelist(ref employeeList2);
Console.WriteLine("Updated Employee List with ref: " + string.Join(", ", employeeList2));
// In this example, the ref keyword allows the method to replace the original list with a new one, demonstrating how reference types can be reassigned when passed by reference. so the original list outside the method is updated to the new list created inside the method to empty string list.

// How does the behavior of a 'ref' parameter differ when passed a value type versus a reference type?
// When a 'ref' parameter is used with a value type, the method can modify the original value outside the method.
// When a 'ref' parameter is used with a reference type, the method can modify the reference itself, allowing it to point to a new object, in addition to modifying the contents of the object.
