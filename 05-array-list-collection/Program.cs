
/*
    Create a List<int> containing ten prime numbers. 
    Iterate through the list using a foreach loop and calculate the sum of all elements.
*/
List<int> primeNumber = new List<int> {2,3,5,7,11,13,17,19,23,29};

// primeNumber = [2,3,5,7,11,13,17,19,23,29];
int sum = 0;
foreach (int num in primeNumber)
{
    sum += num;
}
Console.WriteLine($"Sum of the prime Numbers: {sum}");


/*
    Initialize an array of five strings representing database table names. 
    Attempt to add a sixth table name and observe why it fails, then rewrite the code using a List<string> to successfully add the sixth item.
*/
// string[] employeeNames = new string[5];
// employeeNames[0] = "Ama";
// employeeNames[1] = "Yaw";
// employeeNames[2] = "Naana";
// employeeNames[3] = "Serwaa";
// employeeNames[4] = "Akua";
// employeeNames[5] = "Helen";


// Console.WriteLine(string.Join(", ",employeeNames));

List<string> employeeNames = new List<string>
{
    "Ama",
    "Yaw",
    "Naana",
    "Serwaa",
    "Akua",
};
Console.WriteLine($" initial list of 5: {string.Join(", ",employeeNames)}");

employeeNames.Add("Helen");

Console.WriteLine($"After the six element was added: {string.Join(", ",employeeNames)}");


/* 
    Create a Dictionary<int, string> where the key is a UserID and the value is a Username. 
    Add three users, then retrieve and print the username associated with a specific ID
*/

Dictionary<int,string> employeeDic = new Dictionary<int, string>()
{
    {001, "Grace"},
    {002, " Esther"},
    {003, "Kwaku"}
};

Console.WriteLine($"username: {employeeDic[001]}");





