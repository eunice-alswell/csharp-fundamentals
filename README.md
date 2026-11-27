# C# Fundamentals — Backend Engineering Studies

This repository brings together my C# lessons, practice exercises, and projects as I build a deeper understanding of backend engineering. It is both a place to keep working code and a record of what I learn along the way: concepts that become clearer, mistakes I encounter, and how I solve them.

The examples are mostly console programs. They start with C# basics and build toward combining those skills in a payroll capstone.

## Learning path

| Lesson | Focus |
| --- | --- |
| [01 — Variables](./01-variables/) | Declaring and assigning variables, constants, inferred types, and printing values. |
| [02 — Data types](./02-dataTypes/) | Common C# types, console input, and value-type versus reference-type behavior. See the [type notes](./02-dataTypes/README.md). |
| [03 — Operators](./03-operators/) | Arithmetic, assignment, comparison, and logical operators, with pension and transaction exercises. |
| [04 — Loops](./04-loops/) | Repetition with loops, a multiplication-table exercise, and working with related employee and salary data. |
| [05 — Arrays, lists, and collections](./05-array-list-collection/) | Fixed-size arrays, resizable lists, dictionaries, and iterating over collections. See the [lesson README](./05-array-list-collection/README.md). |
| [06 — Methods](./06-methods/) | Reusable methods, parameters, return values, and `ref`, `out`, optional, named, and `params` arguments. See the [lesson README](./06-methods/README.md). |
| [07 — Payroll capstone](./07-capstone-payroll/) | A project challenge combining the earlier topics in a small-business payroll program. See the [capstone requirements](./07-capstone-payroll/README.md). |

## Running a lesson

Most lesson folders contain their own `.csproj` file, so run each project from its folder:

```powershell
cd 05-array-list-collection
dotnet run
```

Replace the folder name with the lesson you want to run. The first lesson currently contains a C# source file without a project file.

## Notes and reflections

 As I study, I use it to capture not only the final solution but also the reasoning behind it. For each new concept or exercise, useful reflection prompts include:

- What did I expect the code to do, and what happened instead?
- What mistake or misunderstanding did I encounter?
- How did I identify and fix it?
- What lesson will help me avoid the same issue next time?
- How does this concept apply to backend software?

These reflections grows alongside the lessons and projects.
