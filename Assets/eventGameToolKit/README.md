# Event Game Toolkit

**Version 1.0.0** | Unity 6+

An educational Unity toolkit designed for the "Animation and Interactivity" class. Provides modular, no-code components using UnityEvents to create interactive experiences without writing code.

## 📚 Overview

The Event Game Toolkit is built around an **event-driven architecture** where students visually connect components in the Unity Inspector using UnityEvents. This enables complex interactive behaviors without requiring programming knowledge.

### Core Philosophy

- **Input Components** (Event Sources) - Detect events like key presses, collisions, triggers
- **Action Components** (Event Targets) - Perform actions when triggered (spawn, display, animate)
- **UnityEvents** - Visual connections in the Inspector that wire behaviors together

### What's Included

- **75 components**, grouped under **EGTK** in the Add Component menu. Begin with the **Starter** group.
- **Custom Inspectors** for the components that need them
- **Example scenes** in `ExampleScenes/`

Every component has a **?** button in the Inspector that opens its page on the docs site.

---

## 🚀 Installation

**Working in the class project?** Everything is already installed. Skip this section.

### Adding EGTK to another project: DOTween first

The toolkit needs **DOTween (HOTween v2)**, which is free and **not included**. Get it from the [Unity Asset Store](https://assetstore.unity.com/packages/tools/animation/dotween-hotween-v2-27676), import it from **Window > Package Manager > My Assets**, and run its setup if it asks. Without it the toolkit's scripts will not compile.

### Method 1: Git URL (Recommended)

1. Open Unity 6 Package Manager (**Window > Package Manager**)
2. Click **+ (plus icon)** in top-left
3. Select **Add package from git URL...**
4. Enter: `https://github.com/caseyfarina/eventGameToolKit.git`
5. Click **Add**

### Method 2: Local Installation

1. Clone this repository
2. In Unity Package Manager, click **+ > Add package from disk...**
3. Navigate to the cloned folder and select `package.json`

---

## 📦 Components

The full list, with what each one does, is on the site: **[Component Reference](https://caseyfarina.github.io/egtk-docs/intro.html#reference)**

---

## 📖 Documentation

**[https://caseyfarina.github.io/egtk-docs/](https://caseyfarina.github.io/egtk-docs/)**

The website is the only student documentation. Start with [Introduction & Quick Reference](https://caseyfarina.github.io/egtk-docs/intro.html).

---

## 🎓 Educational Use

### Learning Outcomes

Students will understand:
- Event-driven programming concepts
- Component-based architecture
- Physics and animation principles
- Systems thinking for interactive design

### No-Code Approach

Students create complex interactions by:
1. Adding components to GameObjects
2. Configuring settings in the Inspector
3. Connecting UnityEvents visually
4. Testing and iterating

**Example Flow:**
```
InputTriggerZone (detects player)
  → onTriggerEnterEvent
    → ActionSpawnObject.spawnSinglePrefab() (spawns enemy)
```

---

## 🔧 Technical Requirements

- **Unity Version:** Unity 6 (6000.0.0f1 or later)
- **Render Pipeline:** Universal Render Pipeline (URP) 17.0.3+
- **Required Packages:**
  - Input System 1.11.2+
  - TextMeshPro 3.0.6+
  - Cinemachine 3.1.2+
  - DOTween FREE (installed separately, see Installation)

---

## 📐 Code Conventions

### Naming Pattern
Scripts follow educational naming:
- **Input**[Purpose] - Event sources (e.g., `InputKeyPress`)
- **Action**[Purpose] - Event targets (e.g., `ActionSpawnObject`)
- **Physics**[Purpose] - Movement systems (e.g., `PhysicsBumper`)
- **Game**[Purpose] - Game managers (e.g., `GameHealthManager`)


---

## 🔄 Updates

Students can update the package to get new features and bug fixes:

1. Open Package Manager
2. Find "Event Game Toolkit" in the list
3. Click **Update** button when available

Or via git:
```bash
# In your Unity project's Packages folder
cd Packages/com.caseyfarina.eventgametoolkit
git pull origin main
```

---

## 🤝 Contributing

This is an educational package. For bug reports or feature requests, please contact your instructor.

---

## 📄 License

[Add appropriate license information]

---

## 🙏 Credits

**Author:** Casey Farina
**Course:** Animation and Interactivity
**Powered by:** DOTween FREE, Unity 6, URP

---

## 📞 Support

- **Online Docs:** [https://caseyfarina.github.io/egtk-docs/index.html](https://caseyfarina.github.io/egtk-docs/index.html)
- **Component Questions:** Click the **?** button on the component
- **Instructor Help:** Contact Casey Farina

---

## 📋 Version History

See [CHANGELOG.md](CHANGELOG.md) for detailed version history.

**Current Version: 1.0.0** - 65 educational components, 28 custom editors

### Recent Changes
- **InputMouseInteraction / InputFPMouseInteraction** — modifier key support (Alt, Ctrl, Shift); `resetOnModifierRelease` safety checkbox
- **CharacterControllerFP** — camera look moved to `LateUpdate` for smoother feel; optional `mouseSmoothTime` smoothing; `onSteepSlope` event now fires when walking onto slopes; `TeleportTo()` resets camera smoothing state
- **GameFlagManager / GameFlagListener** — named boolean flags persisting across scenes
- **GameStoreManager** — store system with persistent purchases
- **GameHealthManager / GameCollectionManager / GameInventoryManager** — self-contained UI (text + bar)
