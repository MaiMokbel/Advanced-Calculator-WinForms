### 🧮 Stack-Based Scientific Calculator – Windows Forms Application

### 📖 Overview

Stack-Based Scientific Calculator is a desktop application developed in **C#** using **Windows Forms** that provides an intuitive graphical interface for performing both basic and scientific mathematical calculations.

Unlike a basic calculator that evaluates operations sequentially, this application implements a **stack-based expression evaluation algorithm** to correctly process complete mathematical expressions while respecting **operator precedence** and **parentheses**.

The calculator supports arithmetic operations, trigonometric functions, exponentiation, decimal numbers, and nested parentheses, allowing users to evaluate complex mathematical expressions accurately.

---

###✨ Features

### 🔢 Basic Arithmetic

- Addition (+)
- Subtraction (-)
- Multiplication (×)
- Division (/)

### 📐 Scientific Operations

- Sine (sin)
- Cosine (cos)
- Tangent (tan)
- Exponentiation (^)

### 🧠 Expression Evaluation

- Stack-based expression evaluation
- Supports nested parentheses
- Correct operator precedence
- Decimal numbers
- Multiple mathematical operations

### 🖥 User Interface

- Windows Forms graphical interface
- Responsive button controls
- Large display screen
- Clear (C) button
- Delete (Backspace) button
- Equals (=) evaluation button

---

### 🛠 Technologies Used

- C#
- Windows Forms (WinForms)
- .NET Framework
- Visual Studio
- Object-Oriented Programming (OOP)
- Stack Data Structure

---

### 📂 Project Structure

```
Advanced-Calculator/
│
├── Form1.cs
├── Form1.Designer.cs
├── Program.cs
├── App.config
├── Properties/
└── README.md
```

---

### ⚙️ Supported Operations

| Operation | Symbol |
|-----------|--------|
| Addition | + |
| Subtraction | - |
| Multiplication | × |
| Division | / |
| Power | ^ |
| Parentheses | ( ) |
| Decimal Numbers | . |
| Sine | sin |
| Cosine | cos |
| Tangent | tan |

---

### 🧠 Expression Evaluation

The calculator evaluates mathematical expressions using a **stack-based algorithm**, a common technique used in compilers, interpreters, and expression parsers.

Instead of evaluating expressions from left to right, the application uses stacks to:

- Store operands (numbers)
- Store operators
- Respect operator precedence
- Correctly evaluate expressions inside parentheses
- Handle nested expressions efficiently
- Produce accurate mathematical results

This approach ensures that every expression is evaluated according to standard mathematical rules.

For example:

```
3 + 4 * 2
```

is evaluated as:

```
3 + (4 × 2) = 11
```

rather than:

```
(3 + 4) × 2 = 14
```

Similarly,

```
(5 + 3) * (2 + 1)
```

is correctly evaluated as:

```
24
```

because the calculator processes the expressions inside the parentheses before applying multiplication.

---

### 🚀 How It Works

1. Enter numbers using the numeric buttons.
2. Select one or more mathematical operators.
3. Build complete mathematical expressions.
4. The calculator parses the expression using a stack-based algorithm.
5. Operators are evaluated according to their precedence.
6. Expressions inside parentheses are evaluated first.
7. Press **=** to display the final result.
8. Use:

- **C** to clear the display.
- **Delete** to remove the last entered character.

---

### 📸 Screenshots

### Main Interface

<img width="598" height="531" alt="image" src="https://github.com/user-attachments/assets/85a12ce8-b28b-4297-bd75-b1e5e6a01492" />


---

### Scientific Functions


<img width="975" height="511" alt="image" src="https://github.com/user-attachments/assets/1251f677-f864-4258-a2cd-0fd9469b97ec" />

---

### Expression Evaluation
<img width="726" height="531" alt="image" src="https://github.com/user-attachments/assets/9e4a7dd1-1199-4cfb-b8e3-9d80e57a733c" />

<img width="600" height="526" alt="image" src="https://github.com/user-attachments/assets/588e5b05-cbcd-4b1c-899f-5ea81cd1c9c2" />



---

### 🚀 How to Run

### Requirements

- Windows Operating System
- Visual Studio
- .NET Framework
---

## 📋 Features Implemented

- ✅ Windows Forms GUI
- ✅ Basic Arithmetic Operations
- ✅ Scientific Functions
- ✅ Trigonometric Functions
- ✅ Exponentiation
- ✅ Stack-Based Expression Evaluation
- ✅ Operator Precedence Handling
- ✅ Nested Parentheses Support
- ✅ Decimal Number Support
- ✅ Clear Screen
- ✅ Delete Character
- ✅ Interactive User Interface

---

### 📚 Concepts Demonstrated

- C# Programming
- Windows Forms Development
- Event-Driven Programming
- Object-Oriented Programming
- Data Structures (Stacks)
- Expression Parsing
- Operator Precedence
- Parentheses Handling
- Mathematical Expression Evaluation
- GUI Design
- Desktop Application Development

---

### 📈 Future Improvements

Possible future enhancements include:

- Square root (√)
- Logarithmic functions (log, ln)
- Calculation history
- Degree/Radian mode
- Keyboard input support
- Additional scientific and statistical functions

---

## 👨‍💻 Author
Mai Mokbel  , Noura ELSherbeeny
