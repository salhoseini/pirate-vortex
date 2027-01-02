# Ship

`Pirate-Vortex/Assets/Scripts/Ship`

Generates a ship's main deck and its two raised top decks as grids of 1 * 1 unit tiles.

```mermaid
classDiagram
    Ship --> ShipDeckSettings : stores
    Ship ..> ShipDeckLayout : positions from
    Ship ..> ShipDeckTile : creates, shows and hides
    ShipDeckLayout ..> ShipDeckSettings : reads
    ShipDeckTile --> ShipDeckId
    ShipDeckBuilderWindow ..> ShipDeckBuilder : creates and rebuilds with
    ShipDeckBuilderWindow --> ShipDeckSettings : edits
    ShipDeckBuilder ..> Ship : generates decks
```

- `Ship`: component on the ship's root. `TryGenerateDecks` validates the settings and replaces the decks. `ShowPlaceholders` shows or hides the placeholder tiles.
- `ShipDeckSettings`: deck sizes in tiles (width * length) and the height of the top decks. Also validates them.
- `ShipDeckLayout`: calculates the positions of decks and tiles.
- `ShipDeckTile`: component on each tile, with its deck and grid position.
- `ShipDeckId`: main, front top or back top deck.

Editor only, in `Editor/`:

- `ShipDeckBuilderWindow`: the tool, opened with **Tools > Pirate Vortex > Ship Deck Builder**.
- `ShipDeckBuilder`: creates and rebuilds ships with undo. A prefab asset is opened in Prefab Mode first. Rebuilding a prefab instance replaces its whole `Deck` part as an override, so that instance keeps its own decks when the prefab is rebuilt.

The ship template is `Pirate-Vortex/Assets/Prefabs/Ship/Ship.prefab`, made by the builder with a 3 * 5 main deck, a 2 * 1 front top deck and a 1 * 1 back top deck.

## Hierarchy

```
Ship                    origin: center of the main deck's surface, front is +Z
├─ Deck                 generated, contents replaced by every rebuild
│  ├─ MainDeck          one BoxCollider covering all its tiles
│  │  └─ Tile_x_z       one per tile
│  │     └─ Placeholder mesh only, no collider
│  ├─ FrontTopDeck
│  └─ BackTopDeck
└─ Visuals              3D models go here, never touched by a rebuild
```

The walkable surface comes only from the deck colliders, so models in `Visuals` don't need colliders to be walked on.
The placeholder materials are in `Pirate-Vortex/Assets/Materials/Ship` and are default references of the `Ship` script, so a new `Ship` component gets them in the editor.
