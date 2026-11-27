# C# Fundamentals Capstone — Small Business Payroll

This is the capstone for lessons 1–6. Build a console program that helps a small business record employees, calculate a monthly payroll, and review basic totals. The starter file is `Program.cs`; implement the steps yourself as you work through the challenge.

## Skills to bring together

- Variables, constants, `var`, and the types you have used (`string`, `int`, `decimal`, `bool`, `char`, and `DateTime`).
- Reading input and converting it to the right type.
- Arithmetic, assignment, comparison, and logical operators.
- `if`/`else` decisions and `for`, `while`, or `foreach` loops.
- Arrays, `List<T>`, and `Dictionary<TKey, TValue>`.
- Methods with parameters and return values, plus `ref`, `out`, optional, named, and `params` arguments.

## Scenario

Create a monthly payroll report for a small company. The company has a fixed employer pension contribution rate. The user can enter employees, review the records, calculate contributions and take-home pay, and see a company summary.

## Requirements

1. Define a `const` decimal for the employer pension contribution rate (for example, `13m`). Store the company name in a variable and print a welcome heading.
2. Use `List<string>` for employee names and `List<decimal>` for monthly salaries. Keep matching employees at the same index. Use a `Dictionary<int, string>` to associate each employee's ID with their name.
3. Show a menu repeatedly until the user chooses Exit:
   - Add an employee
   - List employees
   - Show payroll report
   - Give a salary increase to an employee
   - Exit
4. When adding an employee, ask for their name, age, department, active employment status, and monthly salary. Store the name and salary in the lists and the generated ID and name in the dictionary. Use a `char` for a one-character grade or department code, and include a `DateTime` value such as the report date or start date.
5. Reject invalid input where you can: salary and age must be greater than zero, contribution and increase percentages must not be negative, and menu choices must be recognized. If input conversion fails, show a useful message and let the user try again.
6. Write methods to:
   - Calculate a pension amount from a salary and percentage.
   - Calculate take-home pay after employee pension contribution and an optional bonus (default bonus `0m`).
   - Validate a salary using an `out` parameter.
   - Apply a percentage salary increase using `ref`.
   - Sum a variable number of decimal amounts with `params`.
7. Use named arguments at least once when calling a method with optional parameters. Use a `foreach` loop or indexed `for` loop to print the employee list and payroll report.
8. For each employee, show their ID, name, monthly salary, employee pension amount, employer pension amount, and take-home pay. Use `G` or `N2` formatting for money.
9. In the summary, show the employee count, total salary cost, total employer contributions, and the company's total monthly payroll cost. Use comparisons and logical operators for any eligibility or validation rules you add.
10. Handle an empty employee list without errors, and display a clear message instead of an empty report.

## Suggested calculation rules

- Ask the user for each employee's employee pension percentage when adding them.
- `employeePension = salary × employeePercentage / 100`
- `employerPension = salary × employerPercentage / 100`
- `takeHome = salary - employeePension + bonus`
- `companyPayrollCost = salary + employerPension`

Use `decimal` for every money amount. Decide whether inactive employees appear in reports and state your rule in a code comment.

## Stretch goals

- Add a search option that looks up an employee by ID using the dictionary.
- Keep a `List<decimal>` of salaries and display the highest and lowest salary.
- Ask whether to include a bonus for each employee and use a conditional to decide.
- Add an option to remove an employee while keeping the lists and dictionary in sync.

## Run the project

```powershell
cd 07-capstone-payroll
dotnet run
```

The starter program only prints a welcome message. Replace the TODO comments in `Program.cs` with your solution.
