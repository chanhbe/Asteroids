![Asteroids Project Poster](poster.png)
# Asteroids - 2D Top-down Shooter Game

## 📌 Project Introduction
[cite_start]This project is a 2D top-down shooter game developed in Unity using the C# programming language for the **Object Oriented Programming (COS20007)** course[cite: 3, 5].

[cite_start]In this game, players control an astronaut facing continuous waves of randomly spawned aliens[cite: 6]. [cite_start]The primary objective is to survive as long as possible by destroying enemies, collecting gems, and activating special skills to maximize the score[cite: 7].

## 🎮 Key Features

### 1. Enemy System & Difficulty
* [cite_start]**Difficulty Levels:** The game includes Easy, Medium, and Hard levels[cite: 16, 17, 28].
* [cite_start]**Scoring System:** Points are awarded based on the size of the destroyed alien[cite: 18, 19]:
    * [cite_start]**Small:** 100 points[cite: 20].
    * [cite_start]**Medium:** 50 points[cite: 21].
    * [cite_start]**Large:** 25 points[cite: 22].

### 2. Item System (Gems)
[cite_start]Players can collect various gems for support[cite: 23]:
* [cite_start]💣 **Bomb Gem:** Clears all enemies currently on the screen[cite: 24].
* [cite_start]❤️ **Heart Gem:** Restores one life to the player[cite: 25].
* [cite_start]🧪 **Flask Gem:** Activates temporary invincibility for 10 seconds[cite: 26, 36]. [cite_start]During the final 3 seconds, the character blinks to signal that the effect is ending[cite: 42, 44].

### 3. Special Skill (Tracking Bullet)
[cite_start]When activated, five bullets are created and automatically targeted at the nearest enemies using the `SetTarget()` method[cite: 32]. [cite_start]This skill has a 10-second cooldown with a visual UI overlay displaying the cooldown status[cite: 34, 38, 39].

## ⌨️ Controls
* [cite_start]**Arrow Keys:** Move the astronaut around the screen[cite: 48, 49].
* [cite_start]**Mouse Click:** Shoot bullets[cite: 50].

## 🛠️ Technical Challenges & Solutions
[cite_start]Implementing the visual cooldown for skills and the effects of various gems presented a technical challenge[cite: 54].

* [cite_start]**Solution:** Used **Coroutines** to manage timed logic and UI overlays, ensuring smooth player feedback and highly modular source code behavior[cite: 55].

## 📐 Source Code Architecture
[cite_start]The project strictly applies **Object-Oriented Programming (OOP)** principles to build interactive and easily extensible gameplay systems[cite: 57].

> [!NOTE]
> [cite_start]The project includes a **Class Diagram** to illustrate the system structure and the relationships between objects within Unity[cite: 41].

---

[cite_start]**Student:** Nguyen Ba Chanh [cite: 3]  
[cite_start]**Student ID:** 104813299 [cite: 3]  
[cite_start]**Course:** COS20007 - Object Oriented Programming [cite: 3]