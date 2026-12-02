using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace ATM.Gameplay
{
    public sealed partial class RunHud
    {
        private GameObject guidePage;
        private Button pauseShortcut;

        private void InitializeGuideControls()
        {
            var canvas = inGamePanel.GetComponentInParent<Canvas>(true).rootCanvas.transform;
            pauseShortcut = GuideButton(canvas, "Pause", "II   TAB", .018f, .913f, .12f, .98f, run.TogglePause);
            pauseShortcut.gameObject.SetActive(false);
            if (gameObject.scene.name != "SampleScene") return;

            var row = characterButton.transform.parent;
            GuideButton(row, "How to Play", "HOW TO PLAY", .078f,.109f,.228f,.185f, () => OpenGuide(false));
            GuideButton(row, "Controls", "CONTROLS", .238f,.109f,.388f,.185f, () => OpenGuide(true));
        }

        private Button GuideButton(Transform parent, string name, string caption,
            float left, float bottom, float right, float top, UnityAction action)
        {
            var button = Instantiate(characterButton, parent, false);
            button.name = name;
            var label = button.GetComponentInChildren<TMP_Text>(true);
            label.text = caption;
            label.fontSizeMax = 34;
            Place((RectTransform)button.transform, left, bottom, right, top);
            button.onClick = new Button.ButtonClickedEvent();
            button.onClick.AddListener(action);
            return button;
        }

        private static void Place(RectTransform rect, float left, float bottom, float right, float top)
        {
            rect.anchorMin = new Vector2(left, bottom);
            rect.anchorMax = new Vector2(right, top);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private void OpenGuide(bool controls)
        {
            menuPanel.SetActive(false);
            if (guidePage != null) Destroy(guidePage);
            guidePage = new GameObject(controls ? "Controls" : "How to Play", typeof(RectTransform), typeof(Image));
            guidePage.transform.SetParent(menuPanel.transform.parent, false);
            Place((RectTransform)guidePage.transform, 0,0,1,1);
            guidePage.GetComponent<Image>().color = new Color(.09f,.105f,.11f);
            GuideButton(guidePage.transform, "Back", "BACK", .065f,.87f,.17f,.95f, () => ShowMenu(menuProfile));
            GuideText(controls ? "CONTROLS" : "HOW TO PLAY", .065f,.66f,.92f,.84f, 78, true);

            if (controls)
            {
                GuideRow(.58f, "W A S D", "Move");
                GuideRow(.50f, "MOUSE", "Aim   /   Hold left click to fire");
                GuideRow(.42f, "SPACE", "Dash once unlocked");
                GuideRow(.34f, "TAB", "Pause or resume   /   Inspect current stats");
                GuideRow(.26f, "1   2   3", "Choose a card   /   Or click the card");
                GuideRow(.18f, "R", "Reroll cards   /   Return to menu on the result screen");
                GuideRow(.10f, "ESCAPE BUTTON", "Click on the card screen to leave with your gold");
            }
            else
            {
                GuideRow(.57f, "FIGHT", "Move with WASD. Aim with the mouse and hold left click to fire.");
                GuideRow(.46f, "COLLECT GOLD", "Defeat every enemy. Walk over dropped coins to collect them.");
                GuideRow(.35f, "GO AGAIN?", "After each wave, pick one card to upgrade and start the next wave.");
                GuideRow(.22f, "ESCAPE WITH GOLD", "To cash out, click ESCAPE on the card screen. Keep all unspent gold.");
                GuideText("Die before escaping and you take home 0 gold.", .315f,.13f,.94f,.21f, 32, true);
            }
        }

        private void GuideRow(float y, string key, string description)
        {
            GuideText(key, .066f,y,.30f,y+.072f, 32, true);
            GuideText(description, .315f,y,.94f,y+.072f, 32, false);
        }

        private void GuideText(string value, float left, float bottom, float right, float top, float size, bool heading)
        {
            var go = new GameObject(value, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(guidePage.transform, false);
            Place((RectTransform)go.transform, left,bottom,right,top);
            var text = go.GetComponent<TextMeshProUGUI>();
            text.font = heading ? characterButton.GetComponentInChildren<TMP_Text>(true).font : baseStats.font;
            text.text = value;
            text.alignment = TextAlignmentOptions.MidlineLeft;
            text.enableAutoSizing = true;
            text.fontSizeMin = size * .70f;
            text.fontSizeMax = size;
            text.color = heading && size < 50 ? new Color(1,.55f,.23f) : new Color(.94f,.92f,.85f);
            text.raycastTarget = false;
        }
    }
}
