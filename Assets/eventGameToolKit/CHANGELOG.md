# Changelog

All notable changes to the Event Game Toolkit will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- **EGTK > Zip Project for Help** in the top menu saves the whole project as a zip on the Desktop, without Library, so a student who is stuck can send it
- Add Component menu groups: **EGTK > Starter** (18 components to learn first), Input, Actions, Game, Characters, Physics, Animation, Puzzle, Effects, 2D, UI, Utilities, Advanced
- **Space Evenly** button on PhysicsPlatformAnimator when waypoint times are uneven

### Changed
- Every component's **?** button opens its own page or its row in the component list on the docs site
- Hidden from the Add Component menu, still working in scenes that use them: GameUIManager (use Show UI on each manager), ActionPlatformAnimator (use PhysicsPlatformAnimator), ActionBlinkDecalOptimized (use ActionBlinkDecal), ActionPlayCharacterEmoteAnimation (use InputKeyPress with ActionTriggerAnimatorParameter), DialogueUIController
- Example scenes use each manager's own Show UI display instead of GameUIManager
- Adding or removing a PhysicsPlatformAnimator waypoint keeps the times evenly spaced, unless you set them by hand

### Fixed
- ActionRestartScene and GameStateManager.RestartScene() ignored **On Restart: Reset To Default**, so a persisted score or inventory survived a restart
- One Escape press both freed the cursor and quit the game in first-person scenes
- Player prefab and example scenes used an input asset that is not in the package, so the player could not move in a package install
- Enemies in the example scenes did no damage; projectileExample's ammo limit was disconnected
- README said DOTween is included. It must be installed separately

### Removed
- Markdown guides in `Documentation/`, replaced by https://caseyfarina.github.io/egtk-docs/

## [1.0.0] - 2025-10-28

### Initial Release

Complete educational toolkit with 46 fully-documented components across 8 categories.

### Added

#### Input Components (6)
- InputTriggerZone - 3D collision detection with tag filtering
- InputKeyPress - Simple key press event system
- InputKeyCountdown - Key-based countdown with TextMeshPro display
- InputCheckpointZone - Checkpoint trigger system
- InputMouseInteraction - Mouse-based interaction
- InputQuitGame - Application quit on ESC key

#### Action Components (12 + 4 editors)
- ActionSpawnObject - Manual single object spawning
- ActionAutoSpawner - Automatic object spawner with random intervals
- ActionDisplayText - TextMeshPro text with DOTween animations
- ActionDisplayImage - UI image display with DOTween fade/scale
- ActionDialogueSequence - Complete dialogue system for visual novels
- DialogueUIController - Dialogue UI management (companion)
- ActionDecalSequence - Frame-by-frame URP decal material animation
- ActionDecalSequenceLibrary - Manager for multiple decal sequences
- ActionBlinkDecal - Automatic eye blinking (material-based)
- ActionBlinkDecalOptimized - Optimized blinking (texture-based)
- ActionRestartScene - Scene restart functionality
- ActionRespawnPlayer - Player respawn system
- ActionPlaySound - Audio playback
- ActionEventSequencer - Sequential event execution
- ActionPlatformAnimator - Physics-based platform animation

#### Physics Components (10 + 1 editor)
- CharacterControllerCC - Advanced humanoid controller with moving platforms
- PhysicsBallPlayerController - Simple ball-based physics controller
- PhysicsCharacterController - Rigidbody-based character controller
- PhysicsEnemyController - AI enemy with player detection and chase
- EnemyControllerCC - CharacterController-based AI enemy
- PhysicsBumper - Advanced bumper with DOTween animations
- PhysicsBumperTag - Tag-based bumper variant
- PhysicsPlatformStick - Moving platform attachment system
- PhysicsPlatformAnimator - Physics-based platform movement

#### Game Management (9)
- GameStateManager - Pause and victory state management
- GameTimerManager - Comprehensive timer system (count-up/countdown)
- GameHealthManager - Health system with damage, healing, thresholds
- GameCollectionManager - Score/collection tracking with thresholds
- GameInventorySlot - Inventory management with capacity limits
- GameUIManager - UI data display with DOTween animations
- GameAudioManager - Audio system with mixer integration
- GameCameraManager - Cinemachine camera switching
- GameCheckpointManager - Persistent checkpoint system

#### Puzzle System (2 + 2 editors)
- PuzzleSwitch - Multi-state switch component
- PuzzleSwitchChecker - Verify switch state combinations

#### Animation (1 + 1 editor)
- ActionAnimateTransform - DOTween transform animation with AnimationCurves

#### UI Components (1)
- FadeInFromBlackOnRestart - Automatic scene transition fade

#### Documentation & Tools
- Script Documentation Generator - Auto-generates visual documentation
- CharacterControllerCC_Documentation.md (940 lines)
- DecalAnimationSystem_Documentation.md (830 lines)
- CLAUDE_STUDENT.md - Comprehensive student reference guide

### Technical Details

- **Unity Version:** Unity 6 (6000.0.0f1+)
- **Render Pipeline:** URP 17.0.3+
- **Dependencies:** Input System 1.11.2, TextMeshPro 3.0.6, Cinemachine 3.1.2
- **Animation Engine:** DOTween FREE (included)
- **XML Documentation:** 100% coverage (46/46 scripts)

### DOTween Integration

Replaced 405+ lines of manual coroutine code with DOTween:
- ActionDisplayImage - Fade and scale animations
- ActionDisplayText - Typewriter effect
- FadeInFromBlackOnRestart - Scene transitions (4 lines!)
- GameUIManager - Punch scale and value tweening
- PhysicsBumper - Scale and emission animations with AnimationCurve support
- ActionAnimateTransform - Multi-property animations

### Educational Features

- **No-Code Architecture** - Visual UnityEvent-driven design
- **Modular Components** - Each script serves a specific purpose
- **Comprehensive Examples** - Example scenes in ExampleScenes/
- **Auto-Documentation** - Script Documentation Generator tool
- **Student-Friendly** - Encouraging documentation with Quick Start guides

---

## [Unreleased]

### Planned Features

- Additional puzzle mechanics
- More character controller variants
- Expanded dialogue system with branching
- Save/load system integration
- More example scenes

---

## Version Numbering

We use [Semantic Versioning](https://semver.org/):
- **MAJOR** version: Incompatible API changes
- **MINOR** version: New functionality (backwards-compatible)
- **PATCH** version: Bug fixes (backwards-compatible)

---

[1.0.0]: https://github.com/caseyfarina/eventGameToolKit/releases/tag/v1.0.0
