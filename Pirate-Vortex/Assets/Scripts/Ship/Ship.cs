using System;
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

        [Header("Parts")]
        [Tooltip("Generated tiles and colliders. Everything in here is replaced when the decks are rebuilt.")]
        [SerializeField] private Transform deckRoot;
        [Tooltip("Put the ship's 3D models in here. Rebuilding the decks never touches it.")]
        [SerializeField] private Transform visualsRoot;

        [Header("Placeholder tiles")]
        [Tooltip("Turn off to hide the placeholder tiles. The decks stay walkable.")]
        [SerializeField] private bool showPlaceholders = true;
        [SerializeField] private Material lightPlaceholderMaterial;
        [SerializeField] private Material darkPlaceholderMaterial;

        /// <summary>The sizes the current decks were generated from.</summary>
        public ShipDeckSettings DeckSettings => deckSettings;

        /// <summary>Parent of everything that is generated.</summary>
        public Transform DeckRoot => deckRoot;

        /// <summary>Parent for the ship's 3D models.</summary>
        public Transform VisualsRoot => visualsRoot;

        /// <summary>Shows or hides the placeholder tiles without affecting the colliders.</summary>
        public bool ShowPlaceholders
        {
            get => showPlaceholders;
            set
            {
                showPlaceholders = value;
                ApplyPlaceholderVisibility();
            }
        }

        private void Awake()
        {
            ApplyPlaceholderVisibility();
        }

        private void OnValidate()
        {
            ApplyPlaceholderVisibility();
        }

        /// <summary>
        /// Replaces the decks with new ones. Invalid settings return false with a message and change nothing.
        /// </summary>
        /// <param name="onCreated">Called for each new part, once it is in the ship. Editor tools use it to record undo.</param>
        /// <param name="destroy">Destroys an old part immediately. Editor tools use it to record undo.</param>
        public bool TryGenerateDecks(
            ShipDeckSettings settings,
            out string error,
            Action<GameObject> onCreated = null,
            Action<GameObject> destroy = null)
        {
            if (!settings.IsValid(out error))
            {
                return false;
            }

            if (deckRoot == null)
            {
                deckRoot = CreateChild("Deck", transform, Vector3.zero).transform;
                onCreated?.Invoke(deckRoot.gameObject);
            }

            if (visualsRoot == null)
            {
                visualsRoot = CreateChild("Visuals", transform, Vector3.zero).transform;
                onCreated?.Invoke(visualsRoot.gameObject);
            }

            destroy ??= DestroyGenerated;
            for (int i = deckRoot.childCount - 1; i >= 0; i--)
            {
                destroy(deckRoot.GetChild(i).gameObject);
            }

            foreach (ShipDeckId deck in DeckIds)
            {
                GameObject deckObject = CreateDeck(settings, deck);
                onCreated?.Invoke(deckObject);
            }

            deckSettings = settings;
            return true;
        }

        private GameObject CreateDeck(ShipDeckSettings settings, ShipDeckId deck)
        {
            Vector2Int size = settings.GetSize(deck);
            GameObject deckObject = CreateChild($"{deck}Deck", deckRoot, ShipDeckLayout.GetDeckCenter(settings, deck));

            // One collider for the whole deck, because objects can catch on the seams between separate ones.
            var deckCollider = deckObject.AddComponent<BoxCollider>();
            deckCollider.size = new Vector3(size.x * ShipDeckTile.Size, ShipDeckLayout.DeckThickness, size.y * ShipDeckTile.Size);
            deckCollider.center = new Vector3(0f, -ShipDeckLayout.DeckThickness * 0.5f, 0f);

            for (int z = 0; z < size.y; z++)
            {
                for (int x = 0; x < size.x; x++)
                {
                    var gridPosition = new Vector2Int(x, z);
                    GameObject tile = CreateChild($"Tile_{x}_{z}", deckObject.transform, ShipDeckLayout.GetTilePosition(size, gridPosition));
                    Renderer placeholder = CreatePlaceholder(tile.transform, (x + z) % 2 == 0);
                    tile.AddComponent<ShipDeckTile>().Initialize(deck, gridPosition, placeholder);
                }
            }

            return deckObject;
        }

        private Renderer CreatePlaceholder(Transform tile, bool isLight)
        {
            GameObject placeholder = CreateChild("Placeholder", tile, new Vector3(0f, -ShipDeckLayout.DeckThickness * 0.5f, 0f));
            placeholder.transform.localScale = new Vector3(ShipDeckTile.Size, ShipDeckLayout.DeckThickness, ShipDeckTile.Size);
            placeholder.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

            var placeholderRenderer = placeholder.AddComponent<MeshRenderer>();
            placeholderRenderer.sharedMaterial = isLight ? lightPlaceholderMaterial : darkPlaceholderMaterial;
            placeholderRenderer.enabled = showPlaceholders;
            return placeholderRenderer;
        }

        private void ApplyPlaceholderVisibility()
        {
            if (deckRoot == null)
            {
                return;
            }

            foreach (ShipDeckTile tile in deckRoot.GetComponentsInChildren<ShipDeckTile>(true))
            {
                tile.SetPlaceholderVisible(showPlaceholders);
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
