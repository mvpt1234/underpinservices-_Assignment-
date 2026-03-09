# Unity 2D Elevator Simulation (Multiple Lifts)

## Project Overview

This project is a **2D Elevator Simulation** developed using the **Unity Engine**. The system simulates the behavior of multiple elevators in a building where users can request an elevator by pressing floor buttons. The elevators respond logically by selecting the **nearest available elevator** and moving smoothly between floors.

The goal of this project is to demonstrate **Unity fundamentals, UI interaction, programming logic, and structured code design**.

---

## Features

* **Multiple Elevators:** The system includes **3 elevators** operating in the building.
* **Four Floors:** Ground floor and floors 1, 2, and 3.
* **Floor Call Buttons:** Users can press buttons on each floor to request an elevator.
* **Nearest Elevator Logic:** The system automatically selects the **closest available elevator** to respond to the request.
* **Request Queue System:** Each elevator maintains its **own queue of floor requests**.
* **Smooth Elevator Movement:** Elevators move smoothly between floors rather than teleporting.
* **Floor Display:** Each elevator displays its **current floor using TextMeshPro**.
* **Audio Feedback:** Elevator movement sound plays while the elevator is moving.

---

## Technologies Used

* **Unity Engine**
* **C# Programming Language**
* **TextMeshPro** for floor display
* **Unity UI Components**

---

## Project Structure

Scripts used in the project:

* **ElevatorManager.cs**
  Handles floor button calls and selects the nearest elevator.

* **ElevatorController.cs**
  Controls elevator movement, request queue, floor display, and sound.

* **Floor Buttons**
  UI buttons that send floor requests to the ElevatorManager.

---

## How the System Works

1. The user presses a **floor call button**.
2. The request is sent to the **ElevatorManager**.
3. The manager finds the **nearest available elevator**.
4. The selected elevator adds the request to its **floor queue**.
5. The elevator moves **smoothly** to the requested floor.
6. The **floor display updates** when the elevator reaches a floor.

---

## Setup Instructions

1. Open the project in **Unity Engine**.
2. Ensure all scripts are attached to the appropriate GameObjects.
3. Assign floor positions in the **ElevatorController script**.
4. Add **AudioSource components** to elevators for movement sound.
5. Connect floor buttons to the **CallElevator() function**.

---

## Future Improvements

* Elevator door animations
* Up/Down direction indicators
* Button lighting when pressed
* Improved elevator scheduling logic

---

## Author

Student Project – Unity Underpin Technology Assignment

---

## Submission

Submitted as a **Unity Package (.unitypackage)** including all assets, scripts, and project files.
