
# DevCommandCenter

A centralized developer workspace for managing local .NET projects and learning C#.

![C#](https://img.shields.io/badge/Language-C%23-512BD4)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Platform](https://img.shields.io/badge/Platform-Windows-blue)
![Storage](https://img.shields.io/badge/Storage-JSON-orange)

## Overview

DevCommandCenter is a C# console application designed to simplify everyday developer workflows by combining project management, development commands and a searchable C# knowledge base in one application.

## Purpose and Motivation

I developed this application while studying software development with a specialization in security at JENSEN Yrkeshögskola.

The idea behind DevCommandCenter was to create a centralized workspace where developers can manage their projects, execute common development commands and access programming knowledge without constantly switching between different tools.

My goal was also to strengthen my understanding of C#, object-oriented programming and maintainable software architecture by building an application with a practical purpose.

## Features

### Project Management

- Register, list and search local development projects.
- Open projects in Visual Studio Code.
- Open project directories and PowerShell.
- Run, build, clean and restore .NET projects.
- Update project descriptions.
- Remove projects from the registry.
- Prevent duplicate project paths.
- Automatically save and load project data using JSON.

### C# Knowledge Base

- 59 learning topics across 14 categories.
- Search and browse programming concepts.
- Explanations and practical code examples.
- Topics covering C# fundamentals, OOP, LINQ, collections, exception handling and more.

## Technologies

- C#
- .NET 10
- JSON
- LINQ
- System.Text.Json
- System.Diagnostics
- Git and GitHub

## Programming Concepts Applied

Throughout the development of this project, I have worked with:

- Object-oriented programming (OOP)
- Encapsulation
- Separation of concerns
- Constructor injection
- Generic methods
- Collections and LINQ
- Serialization and deserialization
- Exception handling
- Input validation
- Process management

## Project Structure

```text
DevCommandCenter/
├── Menyer/
├── Modeller/
├── Tjänster/
├── Verktyg/
├── Program.cs
├── DevCommandCenter.csproj
├── .gitignore
└── README.md
```

The application is structured into separate models, services, menus and utility classes to improve readability, maintainability and scalability.

## Getting Started

### Requirements

- .NET 10 SDK
- Windows
- Visual Studio Code for editor integration

### Run the application

Open a terminal in the project directory and execute:

```bash
dotnet restore
dotnet build
dotnet run
```

The current console interface and knowledge base are written in Swedish.

## Future Improvements

As I progress through my education, I plan to continue developing this application with new technologies and programming concepts.

- Automated unit testing with xUnit.
- Database integration using SQLite.
- Improved error handling and logging.
- Expanded knowledge base covering SQL, software testing and security.
- Improved cross-platform compatibility.
- A potential web-based interface using Blazor.

## About the Developer

I am currently studying software development with a specialization in security at JENSEN Yrkeshögskola.

DevCommandCenter is a personal learning and portfolio project that demonstrates my ability to apply theoretical programming knowledge to practical software development.

This project will continue to evolve alongside my education and professional development.