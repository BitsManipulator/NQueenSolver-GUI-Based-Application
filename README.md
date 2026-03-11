# N-Queen Solver Visualizer

[![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Windows Forms](https://img.shields.io/badge/Windows--Forms-0078D4?style=flat&logo=windows&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/)



<div align="center">

![Demo GIF](demo.gif)

*Example: N-Queens problem demo*

</div>

A Windows Forms application that visualizes the backtracking algorithm solving the N-Queens puzzle. This tool provides a real-time view of how the algorithm explores different board configurations to find a valid solution.

## Features

- **Backtracking Visualization**: Watch the algorithm place queens and backtrack in real-time.
- **Configurable Board Size**: Solve for board sizes from 1x1 up to 20x20.
- **Adjustable Speed**: Control the speed of the visualization via the configuration file.
- **Multiple Color Schemes**: Choose between different visual styles for the game board (e.g., Beige/Brown, Beige/Green).
- **Export to Image**: Save the current board configuration as a PNG, JPEG, or BMP image via the "Export" menu.

## Getting Started

1.  **Clone the repository**:
    ```bash
    git clone https://github.com/BitsManipulator/NQueenSolver-GUI-Based-Application.git
    cd NQueenSolver
    ```
2.  **Open the solution**:
    Open `NQueenSolver.slnx` or `NQueenSolver.csproj` in Visual Studio.
3.  **Run the application**:
    Press `F5` to build and run.

Or simply, you could build the project with dotnet commands:
```bash
dotnet build
dotnet run
```

## Configuration

You can customize the application behavior in `App.config`:

- `qcount`: The number of queens (and board size). Valid range: 1-20.
- `speed`: Delay between steps in milliseconds. Valid range: 0-10000ms.
- `color-scheme`: 
  - `0`: Beige/Brown
  - `1`: Beige/Green

```xml
<appSettings>
  <add key="qcount" value="8"/>
  <add key="speed" value="100"/>
  <add key="color-scheme" value="0"/>
</appSettings>
```