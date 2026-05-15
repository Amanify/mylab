# Exercise 2 & Activity 6 — Discussion Answers

---

## Exercise 2: Problems with the Non-MVC Implementation

When everything (UI, input parsing, and arithmetic logic) lives inside `Form1.cs`,
the application suffers from several design problems:

### 1. Code Coupling
- The UI controls (`TextBox`, `Button`, `Label`) are directly tied to the calculation logic.
- Any change to the form layout (e.g., renaming `txtNumber1`) forces a change to the business logic.
- The logic cannot run without the form being loaded.

### 2. Lack of Reusability
- The `Add` operation is buried inside a button-click handler.
- If we wanted to reuse the calculation in a **console app**, **web API**, or **unit test**,
  we would have to copy-paste the code.

### 3. Difficulty in Maintenance
- As the calculator grows (subtract, multiply, divide, scientific functions...),
  the form file becomes huge and unmanageable.
- Bug-fixing becomes risky because UI and logic changes are intertwined.

### 4. Hard to Test
- We cannot unit-test the addition logic because it requires creating the entire form.
- Automated testing of UI is far slower and more fragile than testing pure logic.

---

## Activity 6: Benefits of MVC

After refactoring, the same calculator follows the **Model-View-Controller** pattern:

| Layer | File | Responsibility |
|-------|------|----------------|
| **Model** | `CalculatorModel.cs` | Pure business logic — Add, Subtract, Multiply, Divide |
| **View** | `Form1.cs` | Displays the UI, captures button clicks |
| **Controller** | `CalculatorController.cs` | Receives input from View, calls Model, returns result |

### Benefits Gained

1. **Separation of Concerns**
   Each class has ONE clear job. The Model never touches the UI; the View never does math.

2. **Improved Maintainability**
   Need a new operation? Add a method in the Model and wire it up in the Controller.
   The View only changes if a new button is required.

3. **Scalability**
   The Model can be reused in a console app, ASP.NET API, or mobile app without modification.

4. **Testability**
   `CalculatorModel` can be unit-tested directly:
   ```csharp
   var m = new CalculatorModel();
   Assert.AreEqual(8, m.Add(3, 5));
   ```

5. **Team Collaboration**
   A UI designer can work on `Form1.cs` while a developer works on `CalculatorModel.cs`
   without conflicts.

### Challenges Encountered During Refactoring

- **Mindset shift**: Beginners tend to write logic in event handlers; moving it out feels unnatural at first.
- **More files / boilerplate**: The MVC version has 3 classes instead of 1, which feels heavier for a tiny app
  but pays off as the app grows.
- **Communication flow**: Deciding *who calls whom* (View → Controller → Model) takes practice.
- **Error handling location**: Validating user input (e.g., non-numeric text) is best done in the Controller,
  not the Model.

---

## Conclusion

MVC adds a tiny amount of structure for a huge gain in **clarity, maintainability, and testability**.
Even for a four-button calculator, the pattern pays off the moment the app needs to grow.
