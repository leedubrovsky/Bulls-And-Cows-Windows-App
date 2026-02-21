# Bulls and Cows – Windows Forms Game (C#)

This project implements the classic **Bulls and Cows** logic game as a Windows Forms application written in C#.  
The goal of the game is to guess a hidden sequence of colors within a limited number of attempts while using feedback from the system to refine each guess.

---

## Game Overview

- The computer randomly generates a secret sequence of **4 unique colors**.
- The player chooses the number of attempts (between **4 and 10**) at the beginning of the game.
- In each round the player tries to guess the exact sequence and order of the colors.
- After each guess the game displays feedback using pegs:
  - **Black peg (Bull)** – the guessed color is correct and in the correct position.
  - **Yellow peg (Cow)** – the guessed color exists in the secret sequence but is in the wrong position.
- The game ends when:
  - The player guesses the entire sequence correctly (Win), or
  - The player uses all available attempts without finding the full sequence (Loss).

---

## Features

- Random generation of a valid secret sequence of 4 distinct colors.
- Intuitive Windows Forms user interface:
  - Buttons for selecting colors.
  - Visual board that shows all previous guesses.
  - Peg indicators for bulls and cows next to each guess.
- Configurable number of attempts (from 4 to 10) before the game starts.
- Input validation that prevents invalid guesses (wrong length, missing colors, etc.).
- Clear win/lose messages at the end of the game.
- Option to start a **new game** without closing the application.

---

## How To Run

1. Open the Visual Studio solution.

2. Build the solution.

3. Run the program.

3. Choose the number of attempts and play the game.

