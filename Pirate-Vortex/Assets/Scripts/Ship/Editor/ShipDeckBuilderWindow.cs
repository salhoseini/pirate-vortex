using UnityEditor;
using UnityEngine;

namespace PirateVortex.EditorTools
{
    public class ShipDeckBuilderWindow : EditorWindow
    {
        [SerializeField] private ShipDeckSettings settings = ShipDeckSettings.Default;
        [SerializeField] private Ship selectedShip;

        private string message;

        [MenuItem("Tools/Pirate Vortex/Ship Deck Builder")]
        private static void Open()
        {
            GetWindow<ShipDeckBuilderWindow>("Ship Deck Builder");
        }

        private void OnEnable()
        {
            minSize = new Vector2(320f, 260f);
            Undo.undoRedoPerformed += LoadSelectedShip;
            LoadSelectedShip();
        }

        private void OnDisable()
        {
            Undo.undoRedoPerformed -= LoadSelectedShip;
        }

        private void OnSelectionChange()
        {
            LoadSelectedShip();
        }

        private void LoadSelectedShip()
        {
            GameObject selected = Selection.activeGameObject;
            selectedShip = selected != null ? selected.GetComponentInParent<Ship>(true) : null;
            if (selectedShip != null)
            {
                settings = selectedShip.DeckSettings;
            }

            message = null;
            Repaint();
        }

        private void OnGUI()
        {
            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.ObjectField("Selected Ship", selectedShip, typeof(Ship), true);
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Deck sizes in tiles (1 * 1 unit each)", EditorStyles.boldLabel);
            settings.mainDeck = SizeField("Main Deck", settings.mainDeck);
            settings.frontTopDeck = SizeField("Front Top Deck", settings.frontTopDeck);
            settings.backTopDeck = SizeField("Back Top Deck", settings.backTopDeck);
            settings.topDeckHeight = EditorGUILayout.FloatField("Top Deck Height", settings.topDeckHeight);
            EditorGUILayout.Space();

            bool isValid = settings.IsValid(out string error);
            if (!isValid)
            {
                EditorGUILayout.HelpBox(error, MessageType.Error);
            }
            else if (!string.IsNullOrEmpty(message))
            {
                EditorGUILayout.HelpBox(message, MessageType.Error);
            }

            using (new EditorGUI.DisabledScope(!isValid))
            {
                if (GUILayout.Button("Create New Ship"))
                {
                    Show(ShipDeckBuilder.Create(settings, out error), error);
                }

                using (new EditorGUI.DisabledScope(selectedShip == null))
                {
                    if (GUILayout.Button("Rebuild Selected Ship"))
                    {
                        Show(ShipDeckBuilder.Rebuild(selectedShip, settings, out error), error);
                    }
                }
            }

            if (selectedShip == null)
            {
                EditorGUILayout.HelpBox("Select a ship in the scene or a ship prefab to rebuild its decks.", MessageType.Info);
            }
            else if (EditorUtility.IsPersistent(selectedShip))
            {
                EditorGUILayout.HelpBox("Rebuilding opens the prefab in Prefab Mode. Save it there to keep the changes.", MessageType.Info);
            }
        }

        private void Show(Ship ship, string error)
        {
            if (ship != null)
            {
                Selection.activeGameObject = ship.gameObject;
                LoadSelectedShip();
            }

            message = error;
            GUIUtility.ExitGUI();
        }

        private static Vector2Int SizeField(string label, Vector2Int size)
        {
            Rect row = EditorGUILayout.GetControlRect();
            Rect fields = EditorGUI.PrefixLabel(row, new GUIContent(label));
            float halfWidth = (fields.width - 6f) * 0.5f;
            float oldLabelWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = 44f;
            size.x = EditorGUI.IntField(new Rect(fields.x, fields.y, halfWidth, fields.height), "Width", size.x);
            size.y = EditorGUI.IntField(new Rect(fields.xMax - halfWidth, fields.y, halfWidth, fields.height), "Length", size.y);
            EditorGUIUtility.labelWidth = oldLabelWidth;
            return size;
        }
    }
}
