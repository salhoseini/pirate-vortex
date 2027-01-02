---
description: |-
  In this feature we want to create the game object that is the template for the ship prefab.
  The ship is deck is created via a tool.
  This ship deck is defined as below:
  1- The main deck which is a gird of tiles
  2- Two decks on each end of the ship that are elevated. The two top decks are also is made of grid of tiles.

  We want to be able to define the number of tiles for a ship and have it made:
  example: Main deck 3 * 5, front top deck 2 * 1, back top deck is 1 * 1
  Each tile has a fixed size of a 1 * 1 Unity unit.

  Create this by considering that we will be using 3d models for the ship's visuals with the deck as the walkable surface area for the players and AI enemies.
approved: true
---

## Tasks

- **Ship deck layout and generation (runtime code).** Add a ship component that stores the deck settings: width * length in tiles for the main deck, front top deck and back top deck, plus the height of the top decks above the main deck. From these it generates the three decks as grids of tiles. Each tile is its own game object with a fixed size of 1 * 1 Unity unit, and knows which deck it belongs to and its position in that deck's grid. Layout rules:
  - Sizes are width * length: width runs across the ship (X), length runs from back to front (Z, front is +Z). Each size is a whole number of at least 1.
  - The ship's root is at the center of the main deck, at the height of its walkable surface.
  - The top decks sit directly against the front and back ends of the main deck, not over it, and are centered on the ship's width. An even-width deck next to an odd-width one is therefore offset by half a tile.
  - Both top decks use the same height, adjustable and 1 unit by default.
- **Walkable surface separate from visuals.** Give each deck colliders that exactly cover its tiles and form a flat surface, without gaps or bumps between tiles, for players and AI enemies to walk on. Keep the ship's hierarchy split into a deck part (tiles and colliders) and a visuals part where 3D models are added later. The tiles get a simple placeholder look that can be hidden without affecting the colliders. Regenerating the decks replaces only the deck part and never touches the visuals part.
- **Deck builder tool (editor).** Add an editor tool, opened from the Unity menu, where the user enters the size of each deck and the top deck height, and then creates a new ship or rebuilds the decks of the selected one. It works on ships in a scene and on the ship prefab, supports undo, and rejects invalid sizes with a clear message. The sizes are saved with the ship, so opening the tool on an existing ship shows its current values.
- **Ship template prefab.** Use the tool to create the ship template prefab with the example sizes: main deck 3 * 5, front top deck 2 * 1, back top deck 1 * 1. It contains the generated decks, their colliders and the empty visuals part, ready for ship models to be added.

## Expected Behaviour

- The user can open the deck builder from the Unity menu, enter the number of tiles for the main deck, front top deck and back top deck, and create a ship with exactly those decks.
- With the example sizes, the ship has 18 tiles: 15 on the main deck, 2 on the front top deck and 1 on the back top deck. Every tile measures 1 * 1 Unity unit.
- The front and back top decks are visibly higher than the main deck, and sit against its two ends, centered.
- Changing the sizes of an existing ship and rebuilding replaces the old tiles with the new layout, leaves no old tiles behind, and can be undone.
- Invalid sizes, such as 0 or negative numbers, are rejected with a message and leave the ship unchanged.
- An object with a collider and a rigidbody dropped onto any deck lands and stays on its surface, and can slide across tiles of the same deck without catching on the seams.
- 3D models placed under the ship's visuals part stay in place when the decks are rebuilt, and hiding the placeholder tiles leaves the decks walkable.
- The ship template prefab exists in the project, and can be dragged into a scene and used as it is.
