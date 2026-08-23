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
NumOfStudents = '7'; // assigning an integer variable to char value return the ASCII code of that char
Console.WriteLine(NumOfStudents);

Console.WriteLine("------Boolean Variables------");
bool isStudent = true; // boolean variable can only be assigned to true or false
Console.WriteLine(isStudent);

isStudent = false;
Console.WriteLine(isStudent);

//isStudent = "false"; // boolean value in double quotes is considered as string
isStudent = 1 == 1; //boolean variable accepts comparison statement
Console.WriteLine(isStudent);

isStudent = "Helen" == "Ama";
Console.WriteLine(isStudent);

Console.WriteLine("------double Variables------");
double studentWeight;
studentWeight = 58.90;
Console.WriteLine(studentWeight);

studentWeight = 7.456789456; 
Console.WriteLine(studentWeight);
studentWeight = 70; // double also accepts integer value
Console.WriteLine(studentWeight);
studentWeight = 8907;
//studentWeight = '7.8';
Console.WriteLine(studentWeight);

Console.WriteLine("------char Variables------");
char studentGender;
studentGender = 'F';
Console.WriteLine(studentGender);
// studentGender = 'female';//char variable do not accept more characters even in single quotes
studentGender = '9'; //digits in single quotes are treated as chr unlike integer
Console.WriteLine(studentGender);

Console.WriteLine("------Const Variables------");
const int foundedDate = 2046;
Console.WriteLine(foundedDate);

//foundedDate = 58;//const variables can't be reassigned
const string birthday = "friday";
Console.WriteLine(birthday);

Console.WriteLine("------multiple Variables------"); 
double lengthOfBox,widthOfBox,heightOfBox; // if variables are of the same data type, they can be declared in a single line
lengthOfBox = 79.6;
widthOfBox = 50.90;
heightOfBox = 25.489;
// Console.WriteLine(lengthOfBox,widthOfBox,heightOfBox); // the right way to print multiple variables is to use string interpolation or concatenation
Console.WriteLine($"Length: {lengthOfBox}, Width: {widthOfBox}, Height: {heightOfBox}");

var studentName = "Helen"; // var is a keyword that allows the compiler to infer the data type of the variable based on the assigned value(implicitly typed variable)
Console.WriteLine(studentName);

var message = "Hello World!";
Console.WriteLine(message);
//message = 10.703m;  // var variable can be reassigned to a different value but the new value must be compatible with the original data type
//Console.WriteLine(message);

string name = "Bob";
int numOfMessages = 3;
decimal temperature = 34.4m;
Console.Write("Hello " + name + "! You have " + numOfMessages + " messages in your inbox. The temperature is " + temperature + " Celsius.");

Console.WriteLine(34.40M);
