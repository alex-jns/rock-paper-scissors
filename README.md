# Rock Paper Scissors

A simple C# command line application that allows you to play Rock Paper Scissors against the computer.
The game keeps track of your wins, losses, and ties, and provides a fun way to pass the time.

Uploaded as a historical snapshot of my final Computer Science I project in college.

# Features

- Select from 1P or 2P mode
- Keeps track of wins, losses, and ties
- Rules to refamiliarize yourself with the game
- Sling spells at your friends or foes
 
## Requirements

- Windows 10 or later (64-bit)

## Quick Start

### Option 1 - Download the release

1. Download the latest release from the [Releases](https://github.com/alex-jns/rock-paper-scissors/releases) section of the repository.
2. Extract the downloaded archive to a desired location.
3. Navigate to the extracted folder and run the executable file (e.g., `RockPaperScissors.exe`).

### Option 2 - Clone and run

1. Clone the repository

```bash
git clone https://github.com/alex-jns/rock-paper-scissors.git
cd rock-paper-scissors
```

2. Restore and build

```bash
dotnet restore
dotnet build
```

3. Run

```bash
dotnet run --project "RockPaperScissors.csproj"
```

## Usage

1. From the main menu, select from four modes: 1P, 2P, Rules, or Exit
2. In 1P mode, the CPU will randomly select moves.
3. In 2P mode, play against another person locally or yourself.
4. In Rules, refamiliarize yourself with this timeless classic.
5. Once finished with the game, select Exit to close.
