// // Loops : working repetitive task

// //1: for loop
// Console.WriteLine("For Loop");
// Console.WriteLine("--------------------");
// for (int i = 0;i <= 10; i++)
// {
//     Console.WriteLine(i);
// }

// Console.WriteLine(" ");

// Console.WriteLine("Challenge 4 Solution: Multiplication Table");
// Console.WriteLine("-------------------------------------------");

// Console.Write("Enter a number: ");
// int multiplier = int.Parse(Console.ReadLine()!);
// for(int m = 1;m <=12; m++)
// {
//    int ans = multiplier * m;
//    Console.WriteLine($"{multiplier} X {m} = {ans}");
// }

//2. While loop: continue executing a task whilst the condition remains true.

// Console.WriteLine("While Loop");
// Console.WriteLine("--------------------");

// int num = 1;

// while (num <= 10)
// {
//     Console.WriteLine(num);
//     num++;
// }

// // solution to challange 5: ATM system

// decimal balance = 1000.00m;
// Console.WriteLine($" Menu: \n1. Check Balance\n2. Deposit\n3. Withdraw\n4. Exit\n");

// while (balance > 0)
// {
//     Console.Write("Enter menu number:");
//     string selectedOption = Console.ReadLine()!;
//     if(selectedOption == "1")
//     {
//         Console.WriteLine($"your current balance is {balance}");
//     }
//     if(selectedOption == "2")
//     {
//         Console.Write("Enter Amount you would like to deposit: ");
//         decimal depositAmt = decimal.Parse(Console.ReadLine()!);
//         decimal currentBalance = balance + depositAmt;
//         Console.WriteLine($"Your current balance is {currentBalance}");
//     }
//     if(selectedOption == "3")
//     {
//         Console.Write("Enter Amount you would like to withdraw: ");
//         decimal WithdrawalAmt = decimal.Parse(Console.ReadLine()!);
//         if (WithdrawalAmt < balance)
//         {
//             Console.WriteLine("You don't enough balance, try again");
//         }
//         decimal currentBalance = balance - WithdrawalAmt;
//         Console.WriteLine($"Your current balance is {currentBalance}");
//     }
//     else
//     {
//         Console.WriteLine($"application closed");
//         break;
        
//     }
// }


// // foreach
// string[] veges = ["carrot","cabbage", "onions"];

// foreach (string item in veges)
// {
//   Console.WriteLine(item);  
// }

// basic employee salary report 
string[] employees = {
    "Eunice",
    "Ama",
    "Kofi",
    "Yaw"
};

decimal[] salaries = 
{
    5000,
    4500,
    6000,
    3500
};

Console.WriteLine("Employee salay report");
// foreach (string employee in employees)
// {
//     foreach (decimal salary in salaries)
//     {
//         Console.WriteLine($"{employee} - {salary}");
//     }
// }

/*
the above approach didn't work because foreach is great when you need each item individually.
But when you need to work with two collections where the items correspond by position, an indexed for loop can be useful.
therefore the below
*/


for (int employeeCount = 0; employeeCount<employees.Length; employeeCount++)
{
    Console.WriteLine($"{employees[employeeCount]} - GHS {salaries[employeeCount]}");
}