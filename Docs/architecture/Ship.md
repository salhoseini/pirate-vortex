# Ship

`Pirate-Vortex/Assets/Scripts/Ship`

Generates a ship's main deck and its two raised top decks as grids of 1 * 1 unit tiles.

```mermaid
classDiagram
    Ship --> ShipDeckSettings : stores
    Ship ..> ShipDeckLayout : positions from
    Ship ..> ShipDeckTile : creates
    ShipDeckLayout ..> ShipDeckSettings : reads
    ShipDeckTile --> ShipDeckId
```

- `Ship`: component on the ship's root. `TryGenerateDecks` validates the settings and replaces the decks.
- `ShipDeckSettings`: deck sizes in tiles (width * length) and the height of the top decks. Also validates them.
- `ShipDeckLayout`: calculates the positions of decks and tiles.
- `ShipDeckTile`: component on each tile, with its deck and grid position.
- `ShipDeckId`: main, front top or back top deck.

## Hierarchy

```
Ship                 origin: center of the main deck's surface, front is +Z
└─ Deck              generated, replaced by every rebuild
   ├─ MainDeck
   │  └─ Tile_x_z    one per tile
   ├─ FrontTopDeck
   └─ BackTopDeck
```
