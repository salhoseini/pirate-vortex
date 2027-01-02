using System;
using UnityEngine;

namespace PirateVortex
{
    /// <summary>
    /// The sizes a ship's decks are generated from. Sizes are in tiles:
    /// x is the width across the ship (X), y is the length from back to front (Z).
    /// </summary>
    [Serializable]
    public struct ShipDeckSettings
    {
        public Vector2Int mainDeck;
        public Vector2Int frontTopDeck;
        public Vector2Int backTopDeck;

        [Tooltip("Height of both top decks above the main deck, in units.")]
        public float topDeckHeight;

        public static ShipDeckSettings Default => new ShipDeckSettings
        {
            mainDeck = new Vector2Int(3, 5),
            frontTopDeck = new Vector2Int(2, 1),
            backTopDeck = new Vector2Int(1, 1),
            topDeckHeight = 1f
        };

        public Vector2Int GetSize(ShipDeckId deck)
        {
            switch (deck)
            {
                case ShipDeckId.Main: return mainDeck;
                case ShipDeckId.FrontTop: return frontTopDeck;
                case ShipDeckId.BackTop: return backTopDeck;
                default: throw new ArgumentOutOfRangeException(nameof(deck), deck, null);
            }
        }

        /// <summary>Returns false and a message for the user if no ship can be made from these settings.</summary>
        public bool IsValid(out string error)
        {
            error = GetSizeError("Main deck", mainDeck)
                ?? GetSizeError("Front top deck", frontTopDeck)
                ?? GetSizeError("Back top deck", backTopDeck);

            if (error == null && !(topDeckHeight > 0f && topDeckHeight < float.PositiveInfinity))
            {
                error = $"Top deck height must be greater than 0, but is {topDeckHeight}.";
            }

            return error == null;
        }

        private static string GetSizeError(string deckName, Vector2Int size)
        {
            return size.x >= 1 && size.y >= 1
                ? null
                : $"{deckName} must be at least 1 * 1 tiles, but is {size.x} * {size.y}.";
        }
    }
}
