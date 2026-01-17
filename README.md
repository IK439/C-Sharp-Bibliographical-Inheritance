# C-Sharp-Bibliographical-Inheritance

## Overview

This project is a simple C# console application that models a small library system.  
It demonstrates object-oriented programming concepts such as **inheritance**, **encapsulation**, and **polymorphism**.  

The application allows users to create and manage different types of library resources, including **books**, **periodicals**, and **videos**, and display their details in a readable format.

---

## What the Program Does

- Creates various library resources: `Resource`, `Book`, `Periodical`, and `Video`
- Tracks details such as title, category, status, authors, publication period, director, and runtime
- Updates the status of resources when they are checked out or in use
- Displays resource information in a consistent and readable format
- Supports multiple authors for books

---

## Coding Techniques Demonstrated

This project showcases several key C# and object-oriented programming techniques:

- **Classes and Inheritance** – `Book`, `Periodical`, and `Video` inherit from the base class `Resource`
- **Encapsulation** – Properties with private setters to protect internal state
- **Polymorphism** – Overriding methods such as `UpdateStatus()` and `GetInfo()`
- **Arrays and Null Safety** – Authors are stored in an array and safely initialised to avoid null references
- **Constructors and Base Calls** – Reusing the base class constructor to initialise common properties

---

## Example Output

```
*** Resource Info ***
Title: Mission Impossible
Category: Action
Status: Available

*** Status Update ***
Out

*** Resource Info ***
Title: Harry Potter and the Prisoner of Azkaban
Category: Fantasy
Status: Available

*** Resource Info ***
Title: National Geographic
Category: Nature
Status: Available

*** Status Update ***
In-use

*** Resource Info ***
Title: The Avengers
Category: Sci-Fi
Status: Available
Director: Joss Whedon
Run Time: 143
Media Type: Blu-ray
```
