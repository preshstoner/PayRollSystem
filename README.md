# Employee Payroll & Performance System  

A **C# console application** that:

* Lets the user enter any number of employees.  
* Calculates **gross salary**, **10 % tax**, **net salary**, and adds a **N5,000 bonus** for *Excellent* performers.  
* Validates **hours worked** and **hourly rate** (must be > 0).  
* Skips employees with a performance score < 40.  
* Shows an **individual payroll summary** for each valid employee.  
* Prints a **final report** with employees **sorted by net salary (descending)**.

---

## Features

| Feature | Description |
|---------|-------------|
| **Dynamic employee count** | Prompt for the number of employees (defaults to 3 on invalid input). |
| **Input validation** | Hours and hourly rate must be positive numbers; reprompts on error. |
| **Performance rating** | 85-100 → Excellent, 70-84 → Good, 50-69 → Average, < 50 → Poor. |
| **N5,000 bonus** | Added to net salary for *Excellent* performers. |
| **Skip very poor performers** | Employees with score < 40 are excluded from reports. |
| **Sorted final report** | Employees ordered by net salary (highest to lowest). |

---

## Prerequisites

| Tool | Minimum version |
|------|-----------------|
| **.NET SDK** | .NET 6.0 (LTS) **or** .NET 8.0 (latest) |
| **IDE** (optional) | Visual Studio 2022, Visual Studio Code, JetBrains Rider |
| **Git** | Any recent version |

> *The project targets **.NET 8.0** by default (see `.csproj`).*  

---

## How to Run

### 1. Clone the repository
```bash
git clone (https://github.com/preshstoner/PayRollSystem.git)
cd PayRollSystem
2. Restore dependencies (not needed for a pure console app, but good practice)
bashdotnet restore
3. Build & run
bashdotnet run
You will be prompted for:

Number of employees
Name, department, hours worked, hourly rate, performance score (1-100) for each employee

Sample output (2 employees, one Excellent, one skipped)
text****************Employee Payroll & Performance System*******
Enter the number of employees: 2

Employee Details 1
Enter Employee Name: Alice
Enter Employee Department: IT
Enter Hours Worked: 40
Enter Hourly Rate: 25
Enter performance score (1-100): 90
Excellent! Adding N5000 bonus.

********Employee Payroll Summary Report*********
Employee Name: Alice
Department: IT
Gross Salary: N1000
Tax (10%): N100
Net Salary: N9900
Performance: Excellent

Employee Details 2
...
Very Poor Performance – skipping summary.

*******Net Salary Report (Descending)*******
Alice – Net Salary: N9900 (Excellent)
********End of Report********
Press any key to exit…

Project Structure
textPayRollSystem/
│
├─ PayRollSystem.csproj      # .NET project file (targets .NET 8.0)
├─ Program.cs                # Main entry point + helper method GetValidDouble
└─ README.md                 # This file
All logic lives in Program.cs.
A tiny Employee POCO is defined at the top of the file.

Contributing
We welcome contributions! Follow these steps:

Fork the repository.
Create a feature branch (git checkout -b feature/awesome-thing).
Commit your changes (git commit -m "Add awesome thing").
Push to the branch (git push origin feature/awesome-thing).
Open a Pull Request against main.

Coding Guidelines

Use C# 10+ features (top-level statements are fine).
Keep the console UI clear and consistent.
Add unit tests under a tests/ folder if you introduce new logic.


Possible Enhancements (Ideas for collaborators)

 Save reports to a CSV or JSON file.
 Add unit tests with xUnit or NUnit.
 GUI version (WinForms / WPF / Blazor).
 Configurable tax rate & bonus amount via appsettings.json.
 Support for multiple currencies.


License
MIT License – feel free to use, modify, and distribute.

Happy coding!
Onyemaechi Precious Email – preshstoner@gmail.com
