using System;
using System.Collections.Generic;
using System.Linq;
using LifeGame.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace LifeGame.Unity
{
    /// <summary>
    /// Text and menus, built in code. The canvas is never smaller than 1920x1080 units, so
    /// anything placed inside that area is on screen at every resolution and shape.
    /// Menus work with keyboard, gamepad and mouse.
    /// </summary>
    public sealed class GameUi
    {
        private static readonly Color Backing = new Color(0.09f, 0.08f, 0.1f, 1f);
        private static readonly Color ButtonColor = new Color(0.25f, 0.22f, 0.28f, 1f);
        private static readonly Color Cream = new Color(0.97f, 0.94f, 0.87f, 1f);
        private static readonly Color Gold = new Color(1f, 0.85f, 0.35f, 1f);

        private readonly Font _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        private readonly RectTransform _canvas;
        private readonly GameObject _hud;
        private readonly Text _title, _line, _prompt, _notice;
        private readonly RectTransform _fill;
        private GameObject _menu;
        private GameObject _lastSelected;

        public GameUi(Transform parent)
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(parent, false);
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            _canvas = (RectTransform)go.transform;

            var events = new GameObject("EventSystem", typeof(EventSystem));
            events.transform.SetParent(parent, false);
            events.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();

            _hud = Panel(_canvas, "Hud", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920, 1080), Color.clear);
            _title = Label(_hud.transform, new Vector2(0, 490), new Vector2(1800, 60), 34, Backing);
            _notice = Label(_hud.transform, new Vector2(0, 430), new Vector2(1500, 50), 28, Backing);
            _line = Label(_hud.transform, new Vector2(0, -330), new Vector2(1500, 110), 38, Backing);
            _prompt = Label(_hud.transform, new Vector2(0, -450), new Vector2(1100, 64), 34, Backing);
            _fill = (RectTransform)Panel(_hud.transform, "Progress", new Vector2(0.5f, 0.5f),
                new Vector2(0, -490), new Vector2(1100, 12), Gold).transform;
        }

        /// <summary>Keeps something focused, so a mouse click on nothing cannot strand the keyboard.</summary>
        public void Update()
        {
            var events = EventSystem.current;
            if (_menu == null || events == null) return;
            var selected = events.currentSelectedGameObject;
            if (selected == null)
            {
                events.SetSelectedGameObject(_lastSelected);
                selected = _lastSelected;
            }
            _lastSelected = selected;
            foreach (var outline in _menu.GetComponentsInChildren<Outline>())
                outline.enabled = outline.gameObject == selected;
        }

        public void DrawScene(string title, ScenePlay play, string instruction, string useName, bool saved)
        {
            _hud.SetActive(true);
            Show(_title, title);
            Show(_notice, saved ? "" : "Progress is not being saved.");
            Show(_line, play.Line != "" ? play.Line : instruction);
            var verb = play.Target?.Verb;
            var prompt = verb == null || verb.Prompt == "" ? "" : "[" + useName + "] " + verb.Prompt
                + (play.Target.Label == "" ? "" : "  -  " + play.Target.Label);
            Show(_prompt, prompt);
            _fill.gameObject.SetActive(prompt != "" && verb.Progress > 0f);
            if (verb != null) _fill.localScale = new Vector3(verb.Progress, 1, 1);
        }

        public void HideScene() => _hud.SetActive(false);

        public void CloseMenu()
        {
            if (_menu == null) return;
            _menu.SetActive(false); // Destroy waits until the end of the frame
            UnityEngine.Object.Destroy(_menu);
            _menu = null;
            _lastSelected = null;
        }

        /// <summary>A heading, a few lines, then buttons down the page.</summary>
        public void OpenMenu(string heading, IReadOnlyList<string> lines,
            IReadOnlyList<(string Text, Action Press)> buttons, int focus = 0)
        {
            CloseMenu();
            HideScene();
            const float buttonHeight = 78f, gap = 16f, width = 1100f;
            var height = 170f + lines.Count * 70f + buttons.Count * (buttonHeight + gap);
            _menu = Panel(_canvas, "Menu", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width + 120, height), Backing);

            var y = height / 2f - 70f;
            Label(_menu.transform, new Vector2(0, y), new Vector2(width, 80), 56, Color.clear).text = heading;
            y -= 90f;
            foreach (var text in lines)
            {
                Label(_menu.transform, new Vector2(0, y), new Vector2(width, 66), 30, Color.clear).text = text;
                y -= 70f;
            }
            for (var i = 0; i < buttons.Count; i++)
            {
                var press = buttons[i].Press;
                var button = AddButton(buttons[i].Text, new Vector2(0, y), new Vector2(width, buttonHeight));
                button.onClick.AddListener(() => press());
                if (i == focus) _lastSelected = button.gameObject;
                y -= buttonHeight + gap;
            }
            EventSystem.current?.SetSelectedGameObject(_lastSelected);
        }

        private Button AddButton(string text, Vector2 position, Vector2 size)
        {
            var go = Panel(_menu.transform, "Button " + text, new Vector2(0.5f, 0.5f), position, size, ButtonColor);
            var button = go.AddComponent<Button>();
            button.targetGraphic = go.GetComponent<Image>();
            var outline = go.AddComponent<Outline>();
            outline.effectColor = Gold;
            outline.effectDistance = new Vector2(5, 5);
            outline.enabled = false;
            Label(go.transform, Vector2.zero, size, 34, Color.clear).text = text;
            return button;
        }

        private static void Show(Text label, string text)
        {
            label.text = text;
            label.transform.parent.gameObject.SetActive(text != "");
        }

        /// <summary>Text on its own backing panel.</summary>
        private Text Label(Transform parent, Vector2 position, Vector2 size, int fontSize, Color backing)
        {
            var panel = Panel(parent, "Text", new Vector2(0.5f, 0.5f), position, size, backing);
            var go = new GameObject("Label", typeof(RectTransform));
            go.transform.SetParent(panel.transform, false);
            var rect = (RectTransform)go.transform;
            rect.sizeDelta = size - new Vector2(30, 0);
            var text = go.AddComponent<Text>();
            text.font = _font;
            text.fontSize = fontSize;
            text.color = Cream;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        private static GameObject Panel(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var image = go.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = color.a > 0f;
            return go;
        }

        /// <summary>Lines for the end card. Two rows and no numbers.</summary>
        public static List<string> EndCardLines(GameSession session)
        {
            string Names(bool packed)
            {
                var names = session.FoundHere.Where(m => session.Packed.Contains(m.Id) == packed).Select(m => m.Label).ToList();
                return names.Count == 0 ? "nothing" : string.Join(", ", names);
            }
            return new List<string> { "Carried: " + Names(true), "Left at home: " + Names(false) };
        }
    }
}
