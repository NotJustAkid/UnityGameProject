# Objective Based Game

A 2D top-down game made in Unity to demonstrate gameplay systems: player movement, interaction, inventory and hotbar, NPC dialogue, quests, breakable objects, and save/load. The focus is on the scripts and how they work together, not on level or map design.

## Credits and Attribution

This project was built using the **GameCodeLibrary** tutorial series on YouTube as a starting point: [https://youtu.be/HAVp6Z8b4xA?si=R1Pc1xE1xe2g7kuq]. I did not follow it exactly. I changed parts of the tutorial code and wrote additional scripts myself.

**Art and audio:** [Ninja Adventure Asset Pack](https://pixel-boy.itch.io/ninja-adventure-asset-pack) by Pixel-Boy (sprites, tiles, facesets, and sound).

## What the Demo Shows

The player talks to different NPCs to trigger quests, starting with Mom, then the old man, then the ramen shop owner. Each quest has collect-item objectives. The player collects the items, returns to the NPC to hand in the quest, and receives a reward. The axe reward lets the player cut the logs blocking the road.

## Controls

| Action | Input |
|---|---|
| Move | [WASD / Arrow keys] |
| Interact / talk / continue dialogue | 'E' |
| Open menu and inventory | Tab |
| Break object in front of you | Left click |
| Move or stack an item | Drag and drop |
| Split a stack | Right click the item |
| Drop an item into the world | Drag it outside the inventory |

## Scripts 

| System | Scripts | What it does |
|---|---|---|
| Player | `PlayerMovement`, `InteractionDetector`, `IInteractable` | Movement, animation, footsteps, detecting nearby interactables |
| Inventory | `InventoryController`, `Item`, `ItemDictionary`, `ItemGrabHandler`, `InventorySaveData` | Slots, stacking, drag and drop, splitting stacks, dropping items into the world |
| Hotbar | `HotBarController` | Number-key item use |
| Pickup | `PlayerItemCollector` | Picks up world items and shows a popup |
| Dialogue | `NPC`, `DialogueController`, `NPCdialogue` | Typing effect, choices, auto-progress lines, quest-aware dialogue |
| Quests | `QuestController`, `RewardController` | Collect objectives, quest log, hand-in, item rewards |
| Save / load | `SaveController`, `SaveData` | JSON save of position, map area, inventory, hotbar, chests, quests, gold, shop stock |
| Pause / menu | `PauseController`, `MenuController` | Pauses the game during menus and dialogue |
| Helpers | `GlobalHelper`, `BounceEffect` | Unique IDs for saved objects, bounce effect for dropped items |

## Requirements

- Unity 6000.6.0f1 (Unity 6.6)
- Packages: Input System, Cinemachine, TextMeshPro, Universal RP (2D)

## How to Run

1. Clone or download the repository.
2. Open the folder in Unity Hub using the Unity version above.
3. Open `Assets/Scenes/SampleScene.unity`.
4. Press Play.

## Saving

The save file is `saveData.json` in Unity's `Application.persistentDataPath`. The path is printed in the Console when the game starts. Delete the file to start a new game.

## Known Issues

- Broken objects respawn after loading a saved game
- No cutting animation yet
- Collecting item drop 2 items
- [Anything else you've noticed]

## License

This project is for educational purposes. Tutorial code and third-party assets belong to their original authors.
