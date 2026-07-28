// every line or block of code expects as semicolon at the end to show code completion
Console.WriteLine("Hello World!");

// declaring a variable in C# follows the syntax or pattern: <data type> <variable name> = <value>;
// the data types include: int,string, bool, double(for floating point digits),char
Console.WriteLine("------String Variables------");
string schoolName = "Elshadai Elementary School";
Console.WriteLine(schoolName);

//schoolName = 'Grace Academy'; //the line of code throw an error because string or multiple characters with single quotes are meant for char data type
schoolName = "Grace Academy";
Console.WriteLine(schoolName);

schoolName = "1";
Console.WriteLine(schoolName);


Console.WriteLine("------Interger Variables------");
int NumOfStudents; // variable can be declared without assigning value to it, and later use it
NumOfStudents = 25;
Console.WriteLine(NumOfStudents);

//NumOfStudents = 1.5; //double values can't be implicitly assign to integer value but can be cast(later dive into type casting)
//NumOfStudents = "1"; // numbers or digits assigned to an integer variable with double quotation is treated as string
NumOfStudents = '7'; // assigning an interger variable to char value return the ASCII code of that char
Console.WriteLine(NumOfStudents);
