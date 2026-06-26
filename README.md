# 🛡️ Cybersecurity Awareness Chatbot

[![Version](https://img.shields.io/badge/version-3.0.0-blue.svg)](https://github.com/yourusername/cybersecurity-chatbot/releases)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/platform-Windows-lightgrey.svg)](https://www.microsoft.com/en-us/windows)
[![.NET](https://img.shields.io/badge/.NET-4.7.2%2B-purple.svg)](https://dotnet.microsoft.com/)

An intelligent, AI-powered cybersecurity awareness assistant with voice capabilities, sentiment detection, task management, interactive quizzes, and activity logging. Built with WPF and C# for the College Management System.

## 📋 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Technical Stack](#technical-stack)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Database Setup](#database-setup)
- [Running the Application](#running-the-application)
- [Usage Guide](#usage-guide)
- [Features in Detail](#features-in-detail)
- [Project Structure](#project-structure)
- [Troubleshooting](#troubleshooting)
- [Contributing](#contributing)
- [License](#license)
- [Acknowledgments](#acknowledgments)

## Overview

The Cybersecurity Awareness Chatbot is an interactive desktop application designed to educate users about online safety and cybersecurity best practices. It combines AI-powered conversation, sentiment analysis, memory retention, task management, interactive quizzes, and voice capabilities to create an engaging and comprehensive learning experience.

### 🎯 Key Capabilities

- **Intelligent Conversations**: Understands cybersecurity topics and provides relevant responses
- **Emotional Intelligence**: Detects user sentiment and adjusts responses accordingly
- **Memory System**: Remembers user preferences, name, interests, and conversation history
- **Voice Integration**: Text-to-speech and speech recognition with custom voice recording support
- **Task Management**: Add, view, complete, and delete cybersecurity tasks with reminders
- **Interactive Quizzes**: Test cybersecurity knowledge with multiple-choice questions
- **Activity Logging**: Track all actions taken by the chatbot for accountability
- **NLP Simulation**: Recognizes different phrasings for commands

## Features

### 🤖 Smart Chatbot
- Keyword recognition for 10+ cybersecurity topics
- Context-aware follow-up responses
- Natural conversation flow management
- Personalized responses using user memory

### 🎭 Sentiment Detection
- Identifies user emotions: Positive, Neutral, Worried, Frustrated, Curious
- Empathetic response adjustment
- Real-time sentiment visualization
- Mood tracking throughout conversation

### 🧠 Memory System
- Remembers user's name
- Tracks topics of interest
- Records expressed concerns
- Maintains conversation context
- Persistent session memory

### 🎤 Voice Capabilities
- Text-to-Speech with multiple voice options
- Speech recognition for voice input
- Custom voice recording support
- Adjustable speech rate and volume
- Fallback to system voices

### 📋 Task Management (Part 3)
- Add cybersecurity tasks with descriptions
- Set reminders for tasks (e.g., "Remind me in 7 days")
- View all tasks with status and reminder dates
- Mark tasks as completed
- Delete tasks
- MySQL database integration for persistent storage

### 🎯 Interactive Quizzes (Part 3)
- Multiple-choice cybersecurity questions
- Immediate feedback with explanations
- Score tracking and progress monitoring
- Randomized questions for variety
- Performance-based feedback

### 📊 Activity Logging (Part 3)
- Track all user actions and bot responses
- Log task additions, completions, and deletions
- Record quiz attempts and answers
- Monitor voice commands and conversations
- View and clear activity history

### 🎨 User Interface
- Modern dark theme design
- Real-time conversation display
- Sentiment analysis progress bars
- Session statistics tracking
- ASCII art gallery with navigation

### 📊 Conversation Management
- Export chat history to text files
- Clear conversation option
- Session duration tracking
- Message count statistics
- Topic quick-access buttons

## Technical Stack

| Component | Technology |
|-----------|------------|
| **Framework** | .NET Framework 4.7.2+ |
| **UI Platform** | WPF (Windows Presentation Foundation) |
| **Programming Language** | C# |
| **Speech Synthesis** | System.Speech |
| **Speech Recognition** | System.Speech.Recognition |
| **Database** | MySQL |
| **Database Connector** | MySql.Data |
| **Audio Support** | System.Media.SoundPlayer |
| **File Handling** | System.IO |
| **Dialog Services** | Microsoft.Win32 |

## Prerequisites

### Required Software
- **Windows 10/11** (64-bit recommended)
- **Visual Studio 2019 or 2022** (any edition)
- **.NET Framework 4.7.2** or higher
- **MySQL Server** (5.7 or higher)
- **MySQL Workbench** (optional, for database management)

### Required NuGet Packages
```xml
<PackageReference Include="System.Speech" Version="7.0.0" />
<PackageReference Include="MySql.Data" Version="8.0.33" />
