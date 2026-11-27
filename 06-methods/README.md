# Lesson 6 — Methods

Methods package a set of instructions under a name so you can reuse them. They help split a program into smaller pieces that are easier to understand and maintain.

## Method shape

```csharp
static returnType MethodName(parameterType parameterName)
{
    // Work goes here
    return value; // omit return when the return type is void
}
```

Call a method by its name and pass arguments that match its parameters. A `void` method performs an action; a method with a return type gives a value back to its caller.

## Topics covered

- **Parameters and arguments**: Parameters are the named inputs in the method definition; arguments are the values supplied when calling it.
- **Pass by value**: C# passes a copy of a value-type argument by default. Changing that parameter does not change the caller's variable.
- **`ref` parameters**: Pass a variable by reference when the method needs to change the caller's variable. The caller must initialize it first.
- **`out` parameters**: Let a method produce additional outputs. The method must assign every `out` parameter before it returns.
- **Optional parameters**: Give a parameter a default value so callers can leave it out. Optional parameters follow required parameters.
- **Named arguments**: Specify arguments by parameter name to make calls easier to read; named arguments can be supplied in a different order.
- **`params`**: Accept zero or more arguments of the same type, collected as an array inside the method.
- **Reference types and lists**: A copied `List<T>` reference still points to the same list, so adding or removing items through it changes that list. Use `ref` only when you need the method to replace the caller's list reference itself.

The examples in `Program.cs` demonstrate these behaviors with employee headcounts, optional employee details, skills, and employee lists.

## Near-real-world challenge — Monthly payroll summary

Build a small payroll utility for a business. The program should collect a set of employees and print a clear payroll summary for each employee.

### Requirements

1. Store at least three employee names and monthly salaries in parallel `List<string>` and `List<decimal>` collections.
2. Write a method that takes a salary and a contribution percentage and **returns** the contribution amount. Use it for both employee and employer contributions.
3. Write a method that takes a salary, required employee contribution percentage, optional employer contribution percentage (default it to `13`), and optional bonus (default it to `0`). Return the take-home amount after employee contribution and bonus. Call it once with defaults and once with named arguments overriding defaults.
4. Write a method that accepts `params decimal[]` and returns their total. Use it to calculate the monthly total contributions across the employees.
5. Write a method with an `out` parameter that reports whether an employee salary is valid (greater than zero) and returns a useful message or result to display.
6. Use a `ref` parameter to apply a one-time salary adjustment to a selected employee's salary, then show that the caller's salary value changed.
7. Print each employee's name, salary, contribution amounts, and take-home pay, followed by the total monthly contributions.

### Try these cases

- A valid salary with normal contribution percentages.
- A zero or negative salary.
- A call using the default employer contribution and bonus.
- A call using named arguments and a bonus.
- A `params` call with several contribution amounts, then with no amounts.

Use `decimal` for money. Keep each calculation or validation in a method instead of putting all the logic in the print loop.

## Run the lesson

```powershell
cd 06-methods
dotnet run
```
