using UnityEngine;

namespace PirateVortex
{
    /// <summary>One tile of a deck. Its transform is at the center of the tile's walkable surface.</summary>
    [DisallowMultipleComponent]
    public class ShipDeckTile : MonoBehaviour
    {
        /// <summary>Width and length of every tile, in units.</summary>
        public const float Size = 1f;

        [SerializeField] private ShipDeckId deck;
        [SerializeField] private Vector2Int gridPosition;
        [SerializeField] private Renderer placeholder;

        public ShipDeckId Deck => deck;

        /// <summary>x counts from the left (-X) edge of the deck, y from its back (-Z) edge. Both start at 0.</summary>
        public Vector2Int GridPosition => gridPosition;

        internal void Initialize(ShipDeckId deckId, Vector2Int position, Renderer placeholderRenderer)
        {
            deck = deckId;
            gridPosition = position;
            placeholder = placeholderRenderer;
        }

        internal void SetPlaceholderVisible(bool visible)
        {
            if (placeholder != null)
            {
                placeholder.enabled = visible;
            }
        }
    }
}
