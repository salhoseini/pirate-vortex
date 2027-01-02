using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PirateVortex.EditorTools
{
    /// <summary>Creates ships and rebuilds their decks in the editor, with undo.</summary>
    public static class ShipDeckBuilder
    {
        /// <summary>Creates a ship in the open scene, or inside the prefab that is open in Prefab Mode.</summary>
        /// <returns>The new ship, or null and a message if the settings are invalid.</returns>
        public static Ship Create(ShipDeckSettings settings, out string error)
        {
            if (!settings.IsValid(out error))
            {
                return null;
            }

            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName("Create Ship");

            var ship = new GameObject("Ship").AddComponent<Ship>();
            ship.TryGenerateDecks(settings, out error);

            PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
            if (stage != null)
            {
                ship.transform.SetParent(stage.prefabContentsRoot.transform, false);
            }

            GameObjectUtility.EnsureUniqueNameForSibling(ship.gameObject);
            Undo.RegisterCreatedObjectUndo(ship.gameObject, "Create Ship");
            return ship;
        }

        /// <summary>
        /// Rebuilds the decks of a ship. A prefab asset is opened in Prefab Mode first, because assets don't support undo.
        /// </summary>
        /// <returns>The rebuilt ship, or null and a message if nothing was changed.</returns>
        public static Ship Rebuild(Ship ship, ShipDeckSettings settings, out string error)
        {
            if (!settings.IsValid(out error))
            {
                return null;
            }

            if (EditorUtility.IsPersistent(ship))
            {
                ship = OpenInPrefabMode(ship);
                if (ship == null)
                {
                    error = "The ship prefab could not be opened. Open it in Prefab Mode and rebuild the ship there.";
                    return null;
                }
            }

            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Rebuild Ship Decks");
            Undo.RegisterCompleteObjectUndo(ship, "Rebuild Ship Decks");

            // An instance replaces the prefab's whole deck part. If it replaced only the contents,
            // rebuilding the prefab later would add the prefab's new decks to the instance's own.
            if (ship.DeckRoot != null && IsFromPrefab(ship.DeckRoot.gameObject))
            {
                Undo.DestroyObjectImmediate(ship.DeckRoot.gameObject);
            }

            ship.TryGenerateDecks(
                settings,
                out error,
                created => Undo.RegisterCreatedObjectUndo(created, "Rebuild Ship Decks"),
                Undo.DestroyObjectImmediate);

            // Record the ship again with its new values. Without this, redo restores the tiles but not the saved sizes.
            Undo.RegisterCompleteObjectUndo(ship, "Rebuild Ship Decks");

            EditorUtility.SetDirty(ship);
            PrefabUtility.RecordPrefabInstancePropertyModifications(ship);
            Undo.CollapseUndoOperations(undoGroup);
            return ship;
        }

        private static bool IsFromPrefab(GameObject gameObject)
        {
            return PrefabUtility.IsPartOfPrefabInstance(gameObject)
                && !PrefabUtility.IsAddedGameObjectOverride(gameObject);
        }

        private static Ship OpenInPrefabMode(Ship shipAsset)
        {
            // The ship can be nested inside another prefab, so find it again by its place in the hierarchy.
            string path = AnimationUtility.CalculateTransformPath(shipAsset.transform, shipAsset.transform.root);
            PrefabStage stage = PrefabStageUtility.OpenPrefab(AssetDatabase.GetAssetPath(shipAsset));
            if (stage == null)
            {
                return null;
            }

            Transform root = stage.prefabContentsRoot.transform;
            Transform shipTransform = path.Length == 0 ? root : root.Find(path);
            return shipTransform != null ? shipTransform.GetComponent<Ship>() : null;
        }
    }
}
