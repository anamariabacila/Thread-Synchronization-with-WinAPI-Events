# Thread Synchronization with WinAPI Events

A Windows Forms application written in C# that demonstrates basic thread creation, control, and timing using WinAPI functions.  
The project was developed as part of an Operating Systems laboratory assignment and focuses on working directly with Windows API thread-related functions through P/Invoke.

## Overview

This application creates three independent threads, each associated with a progress bar.  
Each thread updates its own progress bar at a different speed, allowing the user to start, suspend, and resume thread execution from the graphical interface.

The project illustrates how native Windows API functions can be called from C# in order to manage threads and synchronization-related objects.

## Features

- Graphical Windows Forms interface
- Three independent progress bars
- Separate thread for each progress bar
- Start, suspend, and resume functionality for each thread
- Usage of WinAPI thread functions through P/Invoke
- Usage of WinAPI event objects and wait functions
- Different execution delays for each thread

## Technologies Used

- C#
- Windows Forms
- .NET Framework 4.7.2
- WinAPI / Kernel32.dll
- P/Invoke

## WinAPI Functions Used

The project uses several native Windows API functions, including:

- `CreateThread`
- `SuspendThread`
- `ResumeThread`
- `CreateEvent`
- `WaitForSingleObject`

These functions are declared in the `WinApiClass.cs` file and are called from the main form logic.

## How It Works

When the application starts, three WinAPI event handles are created.  
Each progress bar has a corresponding thread:

- Thread 1 updates the first progress bar with a delay of 60 ms
- Thread 2 updates the second progress bar with a delay of 20 ms
- Thread 3 updates the third progress bar with a delay of 80 ms

Each button controls one thread:

1. On the first click, the thread is created and started.
2. If the thread is running, clicking the button suspends it.
3. If the thread is suspended, clicking the button resumes it.

This makes it easy to observe how each thread behaves independently.

## Project Structure

```text
Thread-Synchronization-with-WinAPI-Events/
│
├── lab3_SO/
│   ├── Form1.cs              # Main form logic and thread control
│   ├── Form1.Designer.cs     # Windows Forms UI components
│   ├── Program.cs            # Application entry point
│   ├── WinApiClass.cs        # WinAPI declarations and helper structures
│   ├── App.config
│   └── lab3_SO.csproj
│
├── lab3_SO.slnx
├── .gitignore
├── .gitattributes
└── README.md
