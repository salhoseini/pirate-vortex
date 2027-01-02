# Expectations: feature_Ship_Game_Object_Mock_up_0

## Ship deck layout and generation (runtime code)
- A ship component stores width * length in tiles for the main, front top and back top decks, and one height shared by both top decks (default 1).
- Generating creates one game object per tile, grouped per deck. Each tile measures 1 * 1 Unity unit and knows its deck and its grid position in that deck.
- Width runs along X and length along Z, with the front at +Z. Sizes are whole numbers of at least 1; invalid sizes are refused and leave the ship unchanged.
- The ship's root is at the center of the main deck, at the height of its walkable surface.
- The top decks sit directly against the front and back ends of the main deck, don't overlap it, are centered on X, and are raised by the top deck height.
- With main 3 * 5, front 2 * 1 and back 1 * 1 there are 15 + 2 + 1 = 18 tiles.
- Generating again leaves no old tiles behind.

## Walkable surface separate from visuals
- Each deck has collision that exactly covers its tiles, with a flat top at the deck's surface and no gaps or bumps between tiles.
- The ship has separate deck (tiles and colliders) and visuals children.
- Tiles have a simple placeholder look that can be hidden without affecting the colliders.
- Regenerating replaces only the deck part. Objects in the visuals part are unchanged.
- A rigidbody with a collider dropped on any deck lands and stays on it, and slides across the tiles of a deck without catching on seams.

## Deck builder tool (editor)
- The tool opens from the Unity menu and has fields for the three deck sizes and the top deck height.
- It can create a new ship and rebuild the selected one, for ships in a scene and for the ship prefab.
- Selecting an existing ship shows the sizes saved with it.
- Creating and rebuilding can be undone.
- Invalid sizes, such as 0 or negative numbers, are rejected with a clear message and leave the ship unchanged.

## Ship template prefab
- A ship template prefab made with the tool's code exists in the project, with main 3 * 5, front top 2 * 1 and back top 1 * 1.
- It contains 18 tiles, the deck colliders and an empty visuals part.
- It can be dragged into a scene and used as it is: no missing scripts, meshes or materials.
