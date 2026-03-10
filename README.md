# EduGarden: AR-Based Plant Growth Learning Application

## Project Overview

EduGarden is an Android-based Augmented Reality (AR) educational application developed using Unity and the Vuforia Engine.
The goal of this project is to enhance primary school students’ understanding of plant biology through immersive 3D visualization and interactive simulation.

Traditional biology education often relies on static textbook diagrams, which makes it difficult for students to understand dynamic processes such as plant growth. EduGarden addresses this limitation by integrating Augmented Reality technology, allowing students to observe plant structures and growth processes in an interactive 3D environment.

---

## Key Features

• **Augmented Reality Visualization**
Students can view 3D plant models in real-world environments through their mobile devices.

• **Interactive Plant Growth Simulation**
The application simulates plant growth stages, allowing students to observe how plants develop over time.

• **3D Models Integration**
Plant models created in Maya are integrated into Unity to provide realistic visualization.

• **User-Friendly UI/UX**
The interface is designed to be intuitive and suitable for primary school students.

• **Mobile Deployment**
The system is built as an Android application that can run on standard mobile devices.

---

## Technologies Used

| Technology     | Purpose                         |
| -------------- | ------------------------------- |
| Unity 2021     | Core development engine         |
| Vuforia Engine | Augmented Reality tracking      |
| C#             | Application logic and scripting |
| Autodesk Maya  | 3D model creation               |
| Android SDK    | Mobile deployment               |

---

## System Architecture

The system integrates several components:

1. **3D Model Layer**
   Plant models are created using Autodesk Maya and imported into Unity.

2. **AR Engine Layer**
   Vuforia Engine provides image recognition and AR tracking functionality.

3. **Application Logic Layer**
   C# scripts control the plant growth simulation and user interaction.

4. **User Interface Layer**
   Unity UI system is used to design an interactive interface suitable for educational purposes.

---

## Project Structure

```
Assets/
    Models/
    Scripts/
    Scenes/
    Prefabs/

Packages/
ProjectSettings/
```

Important Unity generated folders such as `Library`, `Temp`, and `Logs` are excluded from version control.

---

## Installation

1. Clone the repository

```
git clone https://github.com/Melo-yang/EDU.git
```

2. Open the project using Unity Hub

3. Use Unity version:

```
Unity 2021.3 LTS
```

4. Build the project for Android

```
File → Build Settings → Android → Build
```

---

## Application Scenario

EduGarden is designed to support biology education in primary schools by providing:

• interactive learning
• visual understanding of plant growth
• engagement through AR technology

This approach transforms traditional passive learning into an immersive educational experience.

---

## Future Improvements

• AI-based plant recognition
• More plant species and growth simulations
• Integration with classroom teaching materials
• Cloud data synchronization

---

## Authors

**QiuYuan Yang & ZiYu Wang & ZhongHe Zhu & DAVID HOH SHENG ZHONG **

Taylor’s University

---

## License

This project is developed for educational and research purposes.
