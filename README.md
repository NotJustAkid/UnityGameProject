# [Game Title]

A 2D top-down, objective-based game made in Unity. The player completes quests to unlock the way forward. The project focuses on the **gameplay systems** (movement, inventory, quests, dialogue, saving) and not on level or map design.

![Screenshot](docs/screenshot.png)

## Credits and Attribution

This project was built by following the **GameCodeLibrary** tutorial series on YouTube: [link to the playlist].

**Based on the tutorial:**
- [List the systems you followed, e.g. player movement, inventory, hotbar, NPC dialogue, quest system, save/load, map transitions]

**Added or changed by me:**
- `Breakable` / `PlayerClickBreaker`: left click breaks the object in front of the player (the direction they face), and it can drop items
- Tool requirement: blocking wood can only be cut if the player owns an axe, and the axe is given as a quest reward
- Items go to the hotbar first, then the inventory, and both count toward quests
- Dialogue close button that closes whichever NPC is currently talking
- [Anything else you changed, such as new NPCs, quests, or art]

Art, audio, and fonts: [names and links to the asset packs you used].

## Game Objective

[One or two sentences, e.g. "Help your brother reach the town. Complete Mom's quest to receive an axe, then cut the logs blocking the road."]

## Controls

| Action | Input |
|---|---|
| Move | [WASD / Arrow keys] |
| Interact / talk / continue dialogue | [key] |
| Open menu and inventory | Tab |
| Use hotbar item | 1 to 0 |
| Break object in front of you | Left click (requires the right tool) |
| Move or stack an item | Drag and drop |
| Split a stack | Right click the item |
| Drop an item into the world | Drag it outside the inventory |

## Systems Overview

| System | Scripts | What it does |
|---|---|---|
| Player movement | `PlayerMovement` | Rigidbody2D movement, walk animation, footstep sounds |
| Interaction | `InteractionDetector`, `IInteractable` | Detects nearby interactables and shows an interaction icon |
| Inventory | `InventoryController`, `Item`, `ItemGrabHandler`, `ItemDictionary` | Slots, stacking, drag and drop, splitting stacks, dropping items into the world |
| Hotbar | `HotBarController` | Number-key item use, saved and restored |
| Item pickup | `PlayerItemCollector` | Picks up world items and shows a popup |
| Dialogue / NPCs | `NPC`, `DialogueController`, `NPCdialogue` | Typing effect, choices, auto-progress lines, quest-aware dialogue |
| Quests | `QuestController`, `RewardController` | Collect-item objectives, quest log, hand-in, item rewards |
| Breakable objects | `Breakable`, `PlayerClickBreaker` | Cut objects in front of the player, optional tool requirement |
| Map transition | [script names] | [moves the player and changes the camera boundary] |
| Save / load | `SaveController`, `SaveData` | JSON save of position, map area, inventory, hotbar, chests, quests, gold, shop stock |
| Pause | `PauseController`, `MenuController` | Pauses movement during menus and dialogue |
| Shop and currency | `ShopNPC`, `CurrencyController` | Buying, selling, and gold |

## Requirements

- Unity 6000.6.0f1 (Unity 6.6)
- Packages: Input System, Cinemachine, TextMeshPro, 2D Tilemap / Universal RP

## How to Run

1. Clone or download the repository.
2. Open the folder with Unity Hub, using the Unity version above.
3. Open `Assets/Scenes/SampleScene.unity`.
4. Press Play.

## Walkthrough (How to Complete the Game)

1. Talk to [NPC] and accept the quest.
2. Collect [items].
3. Return to [NPC] to hand in the quest and receive [reward].
4. Use the reward to [cut the logs / open the road].

## Saving

The save file is `saveData.json` in Unity's `Application.persistentDataPath`. The path is printed in the Console when the game starts. Delete the file to start a new game.

## Adding Content

- **New item:** create the item prefab and add it to the **end** of the `ItemDictionary` list. IDs come from list position (position + 1), so don't reorder the list or old saves will load the wrong items.
- **New quest:** create a Quest asset with a unique Quest ID, then assign it to the NPC's dialogue asset. For collect objectives, the Objective ID is the item's ID.
- **Choice arrays in dialogue assets:** `Choices`, `Next Dialogue Indexes`, and `Gives Quest` must all be the same size.

## Known Issues / Future Work

- Broken objects respawn after loading a saved game
- No cutting animation yet
- [Anything else, such as shop stock not saving or limited levels]

## License

[This project is for educational purposes. / MIT / etc.] Tutorial code and third-party assets belong to their original authors.
