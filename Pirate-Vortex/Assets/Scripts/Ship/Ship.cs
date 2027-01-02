using UnityEngine;

namespace PirateVortex
{
    /// <summary>
    /// Root of a ship. Stores the deck sizes and generates the decks from them.
    /// The transform is at the center of the main deck, at the height of its walkable surface.
    /// </summary>
    [DisallowMultipleComponent]
    public class Ship : MonoBehaviour
    {
        private static readonly ShipDeckId[] DeckIds = { ShipDeckId.Main, ShipDeckId.FrontTop, ShipDeckId.BackTop };

        // Hidden because changing it without regenerating would no longer match the decks.
        [SerializeField, HideInInspector] private ShipDeckSettings deckSettings = ShipDeckSettings.Default;
        [SerializeField] private Transform deckRoot;

        /// <summary>The sizes the current decks were generated from.</summary>
        public ShipDeckSettings DeckSettings => deckSettings;

        /// <summary>Parent of everything that is generated.</summary>
        public Transform DeckRoot => deckRoot;

        /// <summary>
        /// Replaces the decks with new ones. Invalid settings return false with a message and change nothing.
        /// </summary>
        public bool TryGenerateDecks(ShipDeckSettings settings, out string error)
        {
            if (!settings.IsValid(out error))
            {
                return false;
            }

            if (deckRoot == null)
            {
                deckRoot = CreateChild("Deck", transform, Vector3.zero).transform;
            }

            for (int i = deckRoot.childCount - 1; i >= 0; i--)
            {
                DestroyGenerated(deckRoot.GetChild(i).gameObject);
            }

            foreach (ShipDeckId deck in DeckIds)
            {
                CreateDeck(settings, deck);
            }

            deckSettings = settings;
            return true;
        }

        private void CreateDeck(ShipDeckSettings settings, ShipDeckId deck)
        {
            Vector2Int size = settings.GetSize(deck);
            GameObject deckObject = CreateChild($"{deck}Deck", deckRoot, ShipDeckLayout.GetDeckCenter(settings, deck));

            for (int z = 0; z < size.y; z++)
            {
                for (int x = 0; x < size.x; x++)
                {
                    var gridPosition = new Vector2Int(x, z);
                    GameObject tile = CreateChild($"Tile_{x}_{z}", deckObject.transform, ShipDeckLayout.GetTilePosition(size, gridPosition));
                    tile.AddComponent<ShipDeckTile>().Initialize(deck, gridPosition);
                }
            }
        }

        private static GameObject CreateChild(string childName, Transform parent, Vector3 localPosition)
        {
            var child = new GameObject(childName) { layer = parent.gameObject.layer };
            child.transform.SetParent(parent, false);
            child.transform.localPosition = localPosition;
            return child;
        }

        private static void DestroyGenerated(GameObject generated)
        {
            if (Application.isPlaying)
            {
                // Destroy only takes effect at the end of the frame, so detach it to be gone right away.
                generated.SetActive(false);
                generated.transform.SetParent(null);
                Destroy(generated);
            }
            else
            {
                DestroyImmediate(generated);
            }
        }
    }
}
