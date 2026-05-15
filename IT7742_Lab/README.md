# IT7742 Advanced Programming - Week 8
## Lab: Model-View-Controller (MVC) Pattern

This lab demonstrates the MVC design pattern in C# Windows Forms.

---

## Folder Structure

```
IT7742_Lab/
│
├── NonMVC_Calculator/          # Exercise 1 - Without MVC
│   ├── Form1.cs
│   ├── Form1.Designer.cs
│   └── Program.cs
│
└── MVC_Calculator/             # Exercises 3, 4, 5 - With MVC
    ├── Models/
    │   └── CalculatorModel.cs
    ├── Controllers/
    │   └── CalculatorController.cs
    ├── Views/
    │   ├── Form1.cs
    │   └── Form1.Designer.cs
    └── Program.cs
```

---

## How to Run (Visual Studio)

1. Open **Visual Studio** → **File → New → Project → Windows Forms App (.NET Framework)**.
2. Name it `NonMVC_Calculator` (for Exercise 1) or `MVC_Calculator` (for Exercises 3-5).
3. Replace the auto-generated files with the ones from this folder.
4. Press **F5** to run.

---

## Exercises

| Exercise | Description |
|----------|-------------|
| 1 | Simple Calculator without MVC |
| 2 | Discussion: problems with non-MVC approach |
| 3 | Refactor into MVC |
| 4 | Implement & test MVC |
| 5 | Add Subtract, Multiply, Divide |
| 6 | Wrap-up discussion |

See `DISCUSSION.md` for Exercises 2 and 6 answers.
