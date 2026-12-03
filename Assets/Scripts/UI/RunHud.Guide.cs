using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace ATM.Gameplay
{
    public sealed partial class RunHud
    {
        private enum GuideScreen { HowToPlay, Controls, GoldFaq }

        private GameObject guidePage;
        private Button pauseShortcut;

        private void InitializeGuideControls()
        {
            var canvas = inGamePanel.GetComponentInParent<Canvas>(true).rootCanvas.transform;
            pauseShortcut = GuideButton(canvas, "Pause", "II   TAB", .018f, .913f, .12f, .98f, run.TogglePause);
            pauseShortcut.gameObject.SetActive(false);
            if (gameObject.scene.name != "SampleScene") return;

            var row = characterButton.transform.parent;
            GuideButton(row, "How to Play", "HOW TO PLAY", .078f,.109f,.228f,.185f, () => OpenGuide(GuideScreen.HowToPlay));
            GuideButton(row, "Controls", "CONTROLS", .238f,.109f,.388f,.185f, () => OpenGuide(GuideScreen.Controls));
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

        private void OpenGuide(GuideScreen screen)
        {
            menuPanel.SetActive(false);
            if (guidePage != null)
            {
                guidePage.SetActive(false);
                Destroy(guidePage);
            }
            string pageName = screen == GuideScreen.Controls ? "Controls" : screen == GuideScreen.GoldFaq ? "Gold FAQ" : "How to Play";
            guidePage = new GameObject(pageName, typeof(RectTransform), typeof(Image));
            guidePage.transform.SetParent(menuPanel.transform.parent, false);
            Place((RectTransform)guidePage.transform, 0,0,1,1);
            guidePage.GetComponent<Image>().color = new Color(.09f,.105f,.11f);
            GuideButton(guidePage.transform, "Back", "BACK", .065f,.87f,.17f,.95f, () =>
            {
                if (screen == GuideScreen.GoldFaq) OpenGuide(GuideScreen.HowToPlay);
                else ShowMenu(menuProfile);
            });
            if (screen == GuideScreen.GoldFaq)
            {
                ShowGoldFaq();
            }
            else if (screen == GuideScreen.Controls)
            {
                GuideText("CONTROLS", .065f,.66f,.92f,.84f, 78, true);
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
                ShowHowToPlay();
            }
        }

        private void ShowHowToPlay()
        {
            const TextAlignmentOptions centered = TextAlignmentOptions.Center;
            var faq = GuideButton(guidePage.transform, "Gold FAQ button", "FAQ", .815f, .87f, .935f, .95f,
                () => OpenGuide(GuideScreen.GoldFaq));
            var caption = faq.GetComponentInChildren<TMP_Text>();
            Place(caption.rectTransform, .38f, 0, .95f, 1);
            var icon = new GameObject("Help icon", typeof(RectTransform), typeof(Image));
            icon.transform.SetParent(faq.transform, false);
            Place((RectTransform)icon.transform, .08f, .19f, .39f, .81f);
            var badge = icon.GetComponent<Image>();
            var fit = icon.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth;
            fit.aspectRatio = 1f;
            badge.color = new Color(1f, .55f, .23f);
            badge.raycastTarget = false;
            var question = Instantiate(caption, icon.transform, false);
            Place(question.rectTransform, 0, 0, 1, 1);
            question.text = "?";
            question.alignment = centered;
            question.color = new Color(.09f, .105f, .11f);
            question.raycastTarget = false;

            GuideText("HOW TO PLAY", .12f, .68f, .88f, .81f, 84, true, centered);
            GuideText("Play as a prisoner surrounded by police. Survive the waves and collect as many gold coins as you can.",
                .19f, .52f, .81f, .65f, 36, false, centered);

            GuidePanel("Escape rules", .17f, .18f, .83f, .48f, new Color(.14f, .16f, .16f));

            GuideText("ESCAPE WITH YOUR GOLD", .21f, .376f, .79f, .44f, 40, true, centered);
            GuideText("After clearing a wave, click ESCAPE on the card screen to keep your remaining gold.",
                .22f, .284f, .78f, .366f, 34, false, centered);
            GuideText("DIE BEFORE ESCAPING  /  ALL YOUR GOLD IS GONE", .21f, .207f, .79f, .273f, 34, true, centered);
        }

        private void ShowGoldFaq()
        {
            const TextAlignmentOptions center = TextAlignmentOptions.Center;
            GuideText("GOLD FAQ", .12f, .735f, .88f, .85f, 76, true, center);
            GuideText("How much gold can I take out?", .13f, .65f, .87f, .725f, 38, false, center);
            GuideText("Pick up coins during a wave. Each paid reroll uses some of that gold.", .10f, .565f, .90f, .64f, 29, false, center);

            GuidePanel("Column headings", .10f, .475f, .90f, .55f, new Color(.18f, .20f, .20f));
            GoldTableRow(.475f, .55f, "RUN OUTCOME", "COLLECTED", "SPENT", "GOLD LEFT", "CREDITS KEPT", true);
            GuidePanel("Escape example", .10f, .385f, .90f, .473f, new Color(.13f, .20f, .18f));
            GoldTableRow(.385f, .473f, "Escape", "250", "10", "240", "+240", false);
            GuidePanel("Game over example", .10f, .295f, .90f, .383f, new Color(.21f, .15f, .15f));
            GoldTableRow(.295f, .383f, "Game over", "250", "10", "240", "0", false);

            GuideText("When can I escape?", .10f, .195f, .49f, .27f, 32, true);
            GuideText("After any wave, click ESCAPE on the card screen to turn each remaining gold coin into one credit.",
                .10f, .068f, .48f, .195f, 30, false);
            GuideText("What if I die?", .53f, .195f, .90f, .27f, 32, true);
            GuideText("You lose this run's gold. Credits from earlier escapes are safe. Spend them on permanent upgrades in CHARACTER.",
                .53f, .068f, .90f, .195f, 30, false);
        }

        private void GoldTableRow(float bottom, float top, string outcome, string collected, string spent,
            string remaining, string credits, bool header)
        {
            const TextAlignmentOptions center = TextAlignmentOptions.Center;
            float size = header ? 27 : 37;
            GuideText(outcome, .12f, bottom, .30f, top, size, header);
            GuideText(collected, .30f, bottom, .45f, top, size, header, center);
            GuideText(spent, .45f, bottom, .56f, top, size, header, center);
            GuideText(remaining, .56f, bottom, .71f, top, size, header, center);
            GuideText(credits, .71f, bottom, .89f, top, size, true, center);
        }

        private void GuidePanel(string name, float left, float bottom, float right, float top, Color color)
        {
            var panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(guidePage.transform, false);
            Place((RectTransform)panel.transform, left, bottom, right, top);
            var background = panel.GetComponent<Image>();
            background.color = color;
            background.raycastTarget = false;
        }

        private void GuideRow(float y, string key, string description)
        {
            GuideText(key, .066f,y,.30f,y+.072f, 32, true);
            GuideText(description, .315f,y,.94f,y+.072f, 32, false);
        }

        private void GuideText(string value, float left, float bottom, float right, float top, float size, bool heading,
            TextAlignmentOptions alignment = TextAlignmentOptions.MidlineLeft)
        {
            var go = new GameObject(value, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(guidePage.transform, false);
            Place((RectTransform)go.transform, left,bottom,right,top);
            var text = go.GetComponent<TextMeshProUGUI>();
            text.font = heading ? characterButton.GetComponentInChildren<TMP_Text>(true).font : baseStats.font;
            text.text = value;
            text.alignment = alignment;
            text.enableAutoSizing = true;
            text.fontSizeMin = size * .70f;
            text.fontSizeMax = size;
            text.color = heading && size < 50 ? new Color(1,.55f,.23f) : new Color(.94f,.92f,.85f);
            text.raycastTarget = false;
        }
    }
}
