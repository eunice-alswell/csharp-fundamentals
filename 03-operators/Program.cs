// Operators allows me to perform oprations or do things to data

// there 4 categories of Operators

//1: Arithmetic Operators

Console.WriteLine("Arithmetic Operators");
Console.WriteLine("----------------------");
Console.WriteLine(" ");
int a = 20;
int b = 10;

Console.WriteLine($"addition:{a+b}");
Console.WriteLine($"subtration:{a-b}");
Console.WriteLine($"multiplication:{a*b}");
Console.WriteLine($"Divion:{a/b}");
Console.WriteLine($"module/Remainder:{a%b}");

Console.WriteLine(a^b);

Console.WriteLine(" ");

// 2: Assignment operators
Console.WriteLine("Assignment Operators");
Console.WriteLine("----------------------");
Console.WriteLine(" ");
decimal balance = 400.00m;

Console.WriteLine(balance+=500); // this adds 500 to balance
Console.WriteLine(balance-=500); // subtracts 500 from balance
Console.WriteLine(balance/=500); // divides balance by 500

Console.WriteLine(" ");

//3: Comparison Operators

Console.WriteLine("Comparison Validation");
Console.WriteLine("----------------------");
Console.WriteLine(" ");

int age = 89;

Console.WriteLine(age> 30); // greater than
Console.WriteLine(age == 30); // equal to
Console.WriteLine(age != 30); // not equal to
Console.WriteLine(age < 30); // less than
Console.WriteLine(age <= 30); // less than or equal to
Console.WriteLine(age >= 30); // greater than or equal to



// comparison operators returns boolean values and check the truthfulness of a statement
 Console.WriteLine(" ");


// 4: Logical Operators : to combine conditions

Console.WriteLine("Logical Operators");
Console.WriteLine("----------------------");
Console.WriteLine(" ");
int retirementAge = 50;
bool isRetired = true;

if ( retirementAge>= 60 && isRetired)
{
    Console.WriteLine("Client can access pension contributions");
};

if ( retirementAge == 60 || isRetired == true)
{
    Console.WriteLine("Client can start pension withdrawals");
}
if ( retirementAge != 60)
{
    Console.WriteLine("Cleint has to wait till he/she is 60yrs to start pension withdrawals");
}

Console.WriteLine(" ");

// Solution to Challenge 1

Console.WriteLine("Pension Calculator");
Console.WriteLine("--------------------");

Console.Write("Enter Employee Salary: ");
decimal salary = decimal.Parse(Console.ReadLine()!);

Console.Write("Enter Employee Contribution(%): ");
decimal employeeContPer = decimal.Parse(Console.ReadLine()!);
decimal employeeContAmt = salary * (employeeContPer/100);

Console.Write("Enter Employer Contibution(%): ");
decimal employerContPer = decimal.Parse(Console.ReadLine()!);
decimal employerContAmt = salary * (employerContPer/100);

decimal totalCont = employeeContAmt + employerContAmt;
Console.WriteLine(" ");
Console.WriteLine("Calculating...");
Console.WriteLine(" ");
Console.WriteLine($"Employee Contribution: GHS {employeeContAmt}");
Console.WriteLine($"Employer Contribution: GHS {employerContAmt}");
Console.WriteLine($"Total Contribution: GHS {totalCont}");

Console.WriteLine(" ");

// Solution to Challenge 2

Console.WriteLine("Transaction Validation");
Console.WriteLine("----------------------");
Console.WriteLine(" ");
decimal balanceTV = 2000.00m;
decimal withdrawal;

Console.Write("Enter Withdrawal Amount: ");
withdrawal = decimal.Parse(Console.ReadLine()!);

Console.WriteLine(" ");

if (withdrawal <= 0)
{
    Console.WriteLine("Withdrawal amount must greater than 0");
}
else if (withdrawal >= balance)
{
    Console.WriteLine("Withdrawal amount must greater than 0");
}
else if (withdrawal <= balance && (withdrawal != 0 || withdrawal !< 0))
{
    Console.WriteLine("Withdrawal processing \n\n");
    balanceTV -=withdrawal;
    Console.WriteLine($"Withdrawal Successful. Your current balance is {balanceTV}");
}
else
{
    Console.WriteLine("Unexpected Error, please wait for a moment and try again");
}