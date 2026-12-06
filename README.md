# Objective Based Game

A 2D top-down game made in Unity to demonstrate gameplay systems: player movement, interaction, inventory and hotbar, NPC dialogue, quests, breakable objects, and save/load. The focus is on the scripts and how they work together, not on level or map design.

![Screenshot](docs/screenshot.png)

## Credits and Attribution

This project was built using the **GameCodeLibrary** tutorial series on YouTube as a starting point: [paste playlist link]. I did not follow it exactly. I changed parts of the tutorial code and wrote additional scripts myself.

Art, audio, and fonts: [names and links].

## What the Demo Shows

The player talks to different NPCs to trigger quests, starting with Mom, then the old man, then the ramen shop owner. Each quest has collect-item objectives. The player collects the items, returns to the NPC to hand in the quest, and receives a reward. The axe reward lets the player cut the logs blocking the road.

## Controls

| Action | Input |
|---|---|
| Move | [WASD / Arrow keys] |
| Interact / talk / continue dialogue | [key] |
| Open menu and inventory | Tab |
| Use hotbar item | 1 to 0 |
| Break object in front of you | Left click (requires an axe) |
| Move or stack an item | Drag and drop |
| Split a stack | Right click the item |
| Drop an item into the world | Drag it outside the inventory |

## Scripts Based on the Tutorial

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

## Added or Changed by Me

- **`Breakable` and `PlayerClickBreaker`:** left click breaks the object in front of the player, based on the direction they face, and the object can drop items.
- **Tool requirement:** the blocking wood can only be cut if the player owns an axe. The axe is given as a quest reward.
- **Hotbar-first pickup:** new items go to the hotbar first, then the inventory. Items in the hotbar count toward quests and quest hand-in.
- **Dialogue close button:** closes whichever NPC is currently talking, so one button works for every NPC.
- **Fixes:** quest rewards, dialogue choice arrays, and saving the quantity of stacked hotbar items.
- [Add any other scripts, quests, NPCs, or dialogue you made yourself]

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

## Adding Content

- **New item:** create the item prefab and add it to the **end** of the `ItemDictionary` list. IDs come from list position (position + 1), so don't reorder the list or old saves will load the wrong items.
- **New quest:** create a Quest asset with a unique Quest ID and assign it to the NPC's dialogue asset. For collect objectives, the Objective ID is the item's ID.
- **Dialogue choices:** `Choices`, `Next Dialogue Indexes`, and `Gives Quest` must all be the same size.

## Known Issues

- Broken objects respawn after loading a saved game
- No cutting animation yet
- [Anything else you've noticed]

## License

This project is for educational purposes. Tutorial code and third-party assets belong to their original authors.
