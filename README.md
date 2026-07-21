# Vehicle Manager

A C# console application developed as part of the **TechBridle Foundation Software Development Training – Cohort 2026** for **Module 6: Lesson 2 – C# Control Flow & OOP Principles**.

##  Overview

The Vehicle Manager application demonstrates the use of Object-Oriented Programming (OOP) and control flow in C#. It manages a fleet of vehicles, calculates each vehicle's age, identifies vehicles that require inspection, and categorizes them based on their age.

##  Features

- Create a `Vehicle` class with fields and a constructor.
- Calculate vehicle age using a class method.
- Store vehicles in a `List<Vehicle>`.
- Loop through the fleet using `foreach`.
- Flag vehicles older than 10 years for inspection.
- Count and display the number of vehicles requiring inspection.
- Categorize vehicles as:
  - **New** (0–5 years)
  - **Good** (6–10 years)
  - **Old – Requires Inspection** (11+ years)

##  Technologies Used

- C#
- .NET Console Application
- Object-Oriented Programming (OOP)

##  Project Structure

```
VehicleManager/
│── Program.cs
│── VehicleManager.csproj
└── README.md
```

##  Getting Started

### Prerequisites

- .NET SDK 8.0 or later

### Run the Project

1. Clone the repository:



2. Navigate to the project folder:

```bash
cd VehicleManager
```

3. Run the application:

```bash
dotnet run
```

##  Sample Output

```text
========================================
    VEHICLE MANAGEMENT SYSTEM
========================================
[1] Toyota Corolla (2010) — Age: 16 yrs — Old — Requires Inspection   *** REQUIRES INSPECTION ***
[2] BMW 3 Series (2019) — Age: 7 yrs — Good
[3] Ford Ranger (2014) — Age: 12 yrs — Old — Requires Inspection   *** REQUIRES INSPECTION ***
[4] Volkswagen Polo (2022) — Age: 4 yrs — New
========================================
Total vehicles: 4
Vehicles requiring inspection: 2
========================================
```

##  Concepts Demonstrated

- Classes and Objects
- Constructors
- Methods
- Access Modifiers
- Lists (`List<T>`)
- `foreach` Loops
- `if` Statements
- Switch Expressions
- String Interpolation

##  Author

**Mhangwani Ndima Karabo**

Computer Science Graduate |Software Developer | Techbridle Learner

---

*This project was completed as part of the TechBridle Foundation Software Development Training (Cohort 2026).*
