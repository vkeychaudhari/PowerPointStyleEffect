# PowerPoint Animation POC (WPF)

A WPF Proof of Concept that demonstrates how to recreate common PowerPoint animation effects using native WPF animations and transforms without relying on external libraries.

---

## Overview

This project simulates PowerPoint-like slide animations and timeline behavior in WPF. It provides individual animation effects as well as a sequence player that mimics PowerPoint's **After Previous** animation timing.

The goal of this POC is to build the foundation for a PowerPoint animation engine where animation information can eventually be read from PowerPoint files and played directly inside a WPF application.

---
<img width="814" height="450" alt="animation" src="https://github.com/user-attachments/assets/1e8b5173-7e97-4c5c-b4f9-898c9686914f" />

## Features

### Entrance Effects
- Fade In
- Fly In (Left)
- Wipe (Left → Right)
- Zoom / Grow

### Emphasis Effects
- Spin (360°)

### Motion Effects
- Curved Motion Path with automatic rotation

### Exit Effects
- Fade Out

### Sequence Playback
- PowerPoint-style animation timeline
- Sequential playback using BeginTime offsets
- Mimics "After Previous" behavior

### Reset
- Stops all running animations
- Restores the slide to its initial state

---

## Technologies

- C#
- .NET WPF
- Storyboards
- DoubleAnimation
- RectAnimation
- MatrixAnimationUsingPath
- TranslateTransform
- ScaleTransform
- RotateTransform
- PathGeometry

---

## Project Structure

PptAnimationPoc
│
├── MainWindow.xaml
│ ├── Toolbar Buttons
│ ├── Slide Canvas
│ ├── Title Text
│ ├── Animated Shape
│ ├── Bullet Points
│ ├── Wipe Shape
│ └── Motion Path Object
│
├── MainWindow.xaml.cs
│ ├── Animation Handlers
│ ├── Sequence Player
│ ├── Animation Helpers
│ ├── Motion Path Generator
│ └── Reset Logic


---

## Supported Effects

| Category | Effect |
|------------|--------|
| Entrance | Fade In |
| Entrance | Fly In |
| Entrance | Wipe |
| Entrance | Zoom / Grow |
| Emphasis | Spin |
| Motion | Motion Path |
| Exit | Fade Out |

---

## Sequence Example

The sequence player reproduces PowerPoint's **After Previous** timing:

1. Title Fade In
2. Shape Fly In
3. Bullet 1 Fly In
4. Bullet 2 Fly In
5. Bullet 3 Fly In

## Purpose

This POC demonstrates how PowerPoint-style animations can be implemented entirely with native WPF APIs. It serves as a foundation for building a custom slide animation engine capable of rendering PowerPoint animations inside desktop applications.
