# Guess The Place With Picture

> A C# Windows Forms game where players identify Iranian historical and tourist landmarks by progressively revealing hidden parts of an image.

## Overview

**Guess The Place With Picture** is a desktop game built with **C# and Windows Forms**.

The game presents the player with an image of a well-known Iranian historical or tourist landmark. The image is initially hidden behind a **3×3 grid of numbered tiles**. By revealing individual sections of the image, the player receives limited visual information and attempts to identify the **province** where the location is situated.

The game combines simple visual reasoning with an interactive Windows Forms interface and a collection of Iranian landmarks.

## How It Works

The gameplay follows a simple loop:

1. A location image is selected from the available image resources.
2. The selected image is initially covered by **nine numbered tiles**.
3. The player reveals individual sections of the image by interacting with the numbered tiles.
4. Based on the visible parts of the landmark, the player selects the province they believe the location belongs to.
5. The player submits the answer using the **پاسخ صحیح** button.
6. The application validates the selected answer and provides feedback.
7. A new image can be loaded using **تغییر تصویر** to start another round.

The interface is designed primarily for **Persian/Farsi users** and uses a right-to-left Windows Forms layout.

## Features

* 🎯 Location identification gameplay
* 🧩 3×3 progressive image-reveal system
* 🖼️ Collection of Iranian historical and tourist landmarks
* 🇮🇷 Province-based answer selection
* 🔢 Numbered image-reveal tiles
* 🔄 Manual image/round change
* ✅ Answer validation and feedback
* 🇮🇷 Persian/Farsi user interface
* 🖥️ Native Windows Forms desktop interface
* 📦 Local project resources for landmark images

## Screenshots
### Initial Game State

![Initial Game](docs\screenshots\game.png)

### Answer Feedback

![Answer Feedback](docs/screenshots/answer.png)

## Tech Stack

| Technology             | Purpose                            |
| ---------------------- | ---------------------------------- |
| **C#**                 | Application and game logic         |
| **Windows Forms**      | Desktop user interface             |
| **.NET Framework 4.8** | Application runtime/framework      |
| **System.Drawing**     | Image-related functionality        |
| **Visual Studio**      | Development environment            |
| **Git / GitHub**       | Version control and source hosting |

## Project Structure

```text
Guess-The-Place-With-Picture/
│
├── .gitignore
├── Guess_The_Place.sln
│
└── Guess_The_Place/
    │
    ├── App.config
    ├── Form1.cs
    ├── Form1.Designer.cs
    ├── Form1.resx
    ├── Program.cs
    ├── Guess_The_Place.csproj
    │
    ├── Properties/
    │   ├── AssemblyInfo.cs
    │   ├── Resources.Designer.cs
    │   ├── Resources.resx
    │   ├── Settings.Designer.cs
    │   └── Settings.settings
    │
    └── Resources/
        ├── Eram-Garden-Shiraz-Iran.jpg
        ├── Naqsh-e-Jahan-Square-in-Isfahan.jpg
        ├── Persepolis-1024x683.jpg
        ├── Si-o-Se-Pol-Bridge-Isfahan-Iran-1-1024x682.jpg
        ├── Visiting-Psargadae-in-Shiraz-Iran-1.jpg
        ├── Visiting-Tomb-of-Hafez-in-Shiraz-1.jpg
        └── Yazd-Historic-City-1024x683.jpg
```

### Key Files

| File / Directory            | Description                              |
| --------------------------- | ---------------------------------------- |
| `Form1.cs`                  | Main form and application/game logic     |
| `Form1.Designer.cs`         | Windows Forms UI-generated code          |
| `Form1.resx`                | Form-specific resources                  |
| `Program.cs`                | Application entry point                  |
| `Guess_The_Place.csproj`    | Project configuration and build settings |
| `Properties/Resources.resx` | Project resource definitions             |
| `Resources/`                | Landmark image files used by the game    |
| `App.config`                | Application configuration                |

Build output and temporary Visual Studio files such as `bin/`, `obj/`, and `.vs/` are excluded from version control through `.gitignore`.

## Landmark Resources

The current image collection includes several Iranian historical and tourist locations:

| Location              | Province |
| --------------------- | -------- |
| Eram Garden           | Fars     |
| Naqsh-e Jahan Square  | Isfahan  |
| Persepolis            | Fars     |
| Si-o-Se-Pol Bridge    | Isfahan  |
| Pasargadae            | Fars     |
| Tomb of Hafez         | Fars     |
| Historic City of Yazd | Yazd     |

The project manages these images through its **Windows Forms resource system**, with the resource definitions maintained through `Resources.resx`.

## How to Run

### Requirements

* Windows
* Visual Studio with support for **.NET Framework 4.8**
* .NET Framework 4.8
* Git

### Clone the Repository

```bash
git clone https://github.com/AAM-Machine/Guess-The-Place-With-Picture.git
```

### Open the Project

Open:

```text
Guess_The_Place.sln
```

in Visual Studio.

Then:

1. Allow Visual Studio to load the solution.
2. Build the project.
3. Run the application using **F5** or the Visual Studio Start button.

The application should launch as a standard Windows Forms desktop application.

## Current Status

**Status: Functional**

The current version contains the core gameplay loop:

```text
Select Location
      ↓
Hide Image
      ↓
Reveal Image Sections
      ↓
Select Province
      ↓
Check Answer
      ↓
Display Result
      ↓
Start Another Round
```

The project is currently maintained as a standalone C# Windows Forms application.

## Possible Improvements

The following are potential future improvements and are **not currently implemented**:

* Expand the landmark dataset
* Add difficulty levels
* Introduce a scoring system
* Add a countdown timer
* Track attempts and player performance
* Improve the image-reveal system
* Separate game logic from the UI layer
* Refactor the application into a cleaner architecture
* Modernize the Windows Forms interface
* Add an English-language interface
* Add additional regions and locations across Iran

## Learning Outcomes

This project provides practical experience with:

* C# application development
* Windows Forms
* Event-driven programming
* UI control management
* Image and resource handling
* Randomized game logic
* User input validation
* Project/resource management
* .NET Framework project structure

## Author

**AAM**

GitHub: [@AAM-Machine](https://github.com/AAM-Machine)

## License

This project currently does not specify a license.
