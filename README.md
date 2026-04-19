# C# Final Project 
### Contractor & Subcontractor Management System

---

##  Project Overview
This project is developed as part of the **C# Final Project (Module 10)** to demonstrate key object-oriented programming concepts such as **inheritance, encapsulation, constructors, and method implementation**.

The application simulates a real-world contractor system where subcontractors work different shifts and are paid accordingly. The program allows users to dynamically create multiple subcontractors and calculates their pay, including a shift-based differential.

---

##  Objectives
- Design a base class (`Contractor`)
- Implement a derived class (`Subcontractor`)
- Use constructors and accessor/mutator methods
- Apply inheritance and encapsulation principles
- Create a user-driven system for multiple object creation
- Implement a pay calculation method with business logic

---

##  Class Structure

###  Contractor (Base Class)
Stores general contractor information:
- Contractor Name  
- Contractor Number  
- Contractor Start Date  

**Features:**
- Parameterized constructor  
- Getter and Setter methods for all fields  

---

###  Subcontractor (Derived Class)
Extends the `Contractor` class by adding:
- Shift (1 = Day, 2 = Night)  
- Hourly Pay Rate  

**Features:**
- Inherits all base class properties  
- Additional attributes specific to subcontractors  
- Method to calculate pay  

---

##  Pay Calculation Logic

The program calculates subcontractor pay based on:

- `Total Pay = Hourly Rate × Hours Worked`
- If the subcontractor works a **night shift (Shift = 2)**:
  - A **3% differential** is applied

```text
Night Shift Pay = Base Pay + (Base Pay × 0.03)
