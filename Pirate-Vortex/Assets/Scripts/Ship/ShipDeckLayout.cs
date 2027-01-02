using System;
using UnityEngine;

namespace PirateVortex
{
    /// <summary>Where decks and tiles go. The ship's origin is the center of the main deck's surface.</summary>
    public static class ShipDeckLayout
    {
        /// <summary>How far a deck's collider and placeholder tiles reach below its surface, in units.</summary>
        public const float DeckThickness = 0.2f;

        /// <summary>Center of a deck's surface, relative to the ship.</summary>
        public static Vector3 GetDeckCenter(ShipDeckSettings settings, ShipDeckId deck)
        {
            switch (deck)
            {
                case ShipDeckId.Main:
                    return Vector3.zero;
                case ShipDeckId.FrontTop:
                    return new Vector3(0f, settings.topDeckHeight, GetEndDistance(settings.mainDeck, settings.frontTopDeck));
                case ShipDeckId.BackTop:
                    return new Vector3(0f, settings.topDeckHeight, -GetEndDistance(settings.mainDeck, settings.backTopDeck));
                default:
                    throw new ArgumentOutOfRangeException(nameof(deck), deck, null);
            }
        }

        /// <summary>Center of a tile's surface, relative to the center of its deck.</summary>
        public static Vector3 GetTilePosition(Vector2Int deckSize, Vector2Int gridPosition)
        {
            return new Vector3(
                (gridPosition.x - (deckSize.x - 1) * 0.5f) * ShipDeckTile.Size,
                0f,
                (gridPosition.y - (deckSize.y - 1) * 0.5f) * ShipDeckTile.Size);
        }

        private static float GetEndDistance(Vector2Int mainDeck, Vector2Int topDeck)
        {
            return (mainDeck.y + topDeck.y) * 0.5f * ShipDeckTile.Size;
        }
    }
}
