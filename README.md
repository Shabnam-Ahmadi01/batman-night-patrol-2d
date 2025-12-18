# Batman Night Patrol (2D)

A simple 2D Unity project built to practice **movement control**, **state management**, and **2D lighting** using the Universal Render Pipeline (URP).

The player controls a Batmobile patrolling a night city, with different behavior modes and visual feedback.

---

## Features

### Batmobile Movement
- **W / S** – Move forward / backward  
- **A / D** – Rotate left / right  
- **Shift** – Boost speed  

### Batman States
- **N** – Normal mode  
  - Normal speed  
  - Standard global lighting  

- **C** – Stealth mode  
  - Reduced speed  
  - Dimmed global light  

- **Space** – Alert mode  
  - Flashing red/blue lights  
  - Alarm sound  

State handling is implemented using a simple `enum` and `if/else` logic.

---

## Bat-Signal
- **B** – Toggle Bat-Signal  
- A Bat-Signal composed of:
  - A Batman logo sprite that move around its place a little
  - A 2D Spot Light attached to it
- A foucused 2D Spot Light that casts the light for logo

---

## Technical Notes
- Built with **Unity 2021.3**
- Uses **Universal Render Pipeline (URP)** with **2D Renderer**
- All sprites use `Sprite-Lit-Default`
- Lighting implemented using `Light2D`
- Layers are Default, Background and Player.

---

## Controls Summary

| Key | Action |
|---|---|
| W / S | Move |
| A / D | Rotate |
| Shift | Boost |
| N | Normal mode |
| C | Stealth mode |
| Space | Alert mode |
| B | Toggle Bat-Signal |

---

