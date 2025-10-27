# 🎮 Avea Unity C# - Pokemon RPG Website Game

<div align="center">

![Unity](https://img.shields.io/badge/Unity-2021.3+-black?style=for-the-badge&logo=unity)
![C#](https://img.shields.io/badge/C%23-9.0+-blue?style=for-the-badge&logo=c-sharp)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)
![Platform](https://img.shields.io/badge/Platform-WebGL-orange?style=for-the-badge)

*A fully interactive Pokemon-themed RPG game built with Unity for web deployment*

[🎯 Live Demo](#) | [📖 Documentation](#) | [🐛 Report Issues](https://github.com/Rushant-123/Avea-Unity-Csharp/issues)

</div>

---

## 🌟 Overview

**Avea Unity C#** is a captivating Pokemon-inspired RPG (Role-Playing Game) built entirely in Unity using C#. This web-based game features immersive gameplay mechanics, interactive NPC dialogues, real-time chat systems, and a comprehensive authentication framework. Experience the world of Pokemon through modern web technology!

## ✨ Features

### 🎯 Core Gameplay
- **Interactive World Exploration** - Navigate through beautifully designed Pokemon-style environments
- **NPC Dialogue System** - Engage with various characters through dynamic conversations
- **Real-time Chat** - Seamless communication system with message history
- **Authentication System** - Secure user login and registration with session management

### 🔧 Technical Features
- **Cross-Platform Web Deployment** - Built with Unity WebGL for universal browser compatibility
- **Modular Architecture** - Clean, maintainable C# codebase with separation of concerns
- **Configurable API Integration** - Secure, environment-flexible backend connectivity
- **Professional Asset Management** - Organized sprite sheets, animations, and game assets

### 🎨 Game Assets
- **Pokemon-Style Characters** - Multiple animated NPCs with unique personalities
- **Rich Sprite Collections** - Extensive sprite sheets from Kenney's Roguelike RPG Pack
- **Dynamic Environments** - Town and nature scenes with interactive elements
- **Smooth Animations** - Fluid character movements and UI transitions

## 🚀 Quick Start

### Prerequisites
- **Unity 2021.3+** with WebGL build support
- **Git** for version control
- Modern web browser (Chrome, Firefox, Safari, Edge)

### Installation

1. **Clone the Repository**
   ```bash
   git clone https://github.com/Rushant-123/Avea-Unity-Csharp.git
   cd Avea-Unity-Csharp
   ```

2. **Open in Unity**
   - Launch Unity Hub
   - Click "Add" → "Add project from disk"
   - Select the cloned repository folder

3. **Configure API Endpoints** (Optional)
   - In Unity Editor: `Assets > Create > Pokemon Website > Config`
   - Place the created Config asset in `Assets/Resources/Config/Config.asset`
   - Adjust API URLs as needed for your environment

4. **Build for Web**
   - File → Build Settings
   - Select "WebGL" platform
   - Click "Build" and choose output directory

## 🎮 How to Play

1. **Start the Game** - Launch the built WebGL application in your browser
2. **Create Account** - Register with username, email, and password
3. **Explore the World** - Move your character using WASD or arrow keys
4. **Interact with NPCs** - Walk up to characters and press interaction key
5. **Chat System** - View conversation history and engage in dialogues
6. **Session Management** - Your progress is saved per session

### Controls
- **Movement**: WASD or Arrow Keys
- **Interact**: Spacebar or E key
- **UI Navigation**: Mouse and keyboard
- **Chat History**: Toggle with assigned key

## 🏗️ Project Structure

```
Avea-Unity-Csharp/
├── Assets/
│   ├── Scripts/                 # Core game logic
│   │   ├── AuthManager.cs      # User authentication system
│   │   ├── NPCAPIClient.cs     # NPC interaction handling
│   │   ├── ChatHistoryManager.cs # Chat system management
│   │   ├── ConfigSO.cs         # Configuration management
│   │   └── ...                 # Additional game scripts
│   ├── Scenes/                  # Unity scene files
│   ├── Prefabs/                 # Reusable game objects
│   ├── kenney_roguelike-rpg-pack/ # Game sprites and assets
│   ├── persona assets/          # Character sprites and animations
│   └── Resources/               # Runtime-accessible assets
├── Packages/                    # Unity package dependencies
├── ProjectSettings/             # Unity project configuration
└── UserSettings/               # Editor-specific settings
```

## 🔒 Security & Configuration

This project implements industry-standard security practices:

- **No Hardcoded Secrets** - All API endpoints are configurable through Unity's ScriptableObject system
- **Environment Flexibility** - Easy switching between development, staging, and production environments
- **Clean Commit History** - Comprehensive `.gitignore` prevents accidental secret exposure
- **Secure Authentication** - Session-based user management with proper token handling

### Configuration Setup

1. Create a Config asset via `Assets > Create > Pokemon Website > Config`
2. Move it to `Assets/Resources/Config/Config.asset`
3. Modify API URLs in the Inspector for different environments

```csharp
// Example configuration
public class ConfigSO : ScriptableObject {
    public string authApiUrl = "https://api.avea.world";
    public string npcApiUrl = "https://api.avea.world";
    public string historyApiUrl = "https://api.avea.world";
}
```

## 🛠️ Technologies Used

- **Game Engine**: Unity 2021.3+ with WebGL export
- **Programming Language**: C# 9.0+
- **Build Target**: WebGL for cross-browser compatibility
- **Asset Sources**:
  - Kenney's Roguelike RPG Pack
  - Custom Pokemon-style sprites
  - Unity UI system
- **Version Control**: Git with GitHub hosting

## 🎨 Asset Credits

- **Kenney Roguelike RPG Pack** - Primary sprite collection and tilesets
- **Pokemon-Style Assets** - Custom character sprites and environments
- **UI Elements** - Unity's built-in UI components with custom styling

## 🤝 Contributing

We welcome contributions! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

### Development Guidelines

- Follow C# coding standards and Unity best practices
- Test builds on WebGL target before committing
- Update documentation for new features
- Ensure all new code is commented appropriately

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- **Unity Technologies** for the amazing game engine
- **Kenney.nl** for the beautiful free game assets
- **Open Source Community** for inspiration and tools

## 📞 Support

- **Issues**: [GitHub Issues](https://github.com/Rushant-123/Avea-Unity-Csharp/issues)
- **Discussions**: [GitHub Discussions](https://github.com/Rushant-123/Avea-Unity-Csharp/discussions)
- **Email**: For direct support or collaboration inquiries

---

<div align="center">

**Made with ❤️ using Unity and C#**

⭐ Star this repo if you found it helpful!

[⬆️ Back to Top](#-avea-unity-c---pokemon-rpg-website-game)

</div>
