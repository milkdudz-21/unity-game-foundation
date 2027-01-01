using Foundation.Core;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Foundation.UI
{
    public sealed class LoadingView : MonoBehaviour
    {
        Language language;
        PanelSettings panel;
        Label message;
        VisualElement veil;
        string key;
        public string Device { get; private set; } = "pointer";
        public static string Classify(InputDevice d) =>
            d is Gamepad ? "controller" : d is Touchscreen ? "touch" : "pointer";

        public void Show(Language source)
        {
            language = source;
            key = "boot.loading";
            panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.themeStyleSheet = Resources.Load<ThemeStyleSheet>("Foundation");
            var doc = gameObject.AddComponent<UIDocument>();
            doc.panelSettings = panel;
            veil = doc.rootVisualElement;
            veil.styleSheets.Add(Resources.Load<StyleSheet>("Theme"));
            veil.AddToClassList("veil");
            var mark = new VisualElement();
            mark.AddToClassList("mark");
            veil.Add(mark);
            message = new Label { enableRichText = false };
            message.AddToClassList("message");
            veil.Add(message);
            language.Changed += Refresh;
            Refresh();
        }

        public static Vector4 Insets(Rect safe, int width, int height) =>
            new Vector4(safe.xMin, height-safe.yMax, width-safe.xMax, safe.yMin);

        void Update()
        {
            if (veil == null) return;
            var inset = Insets(Screen.safeArea, Screen.width, Screen.height);
            veil.style.paddingLeft = inset.x;
            veil.style.paddingTop = inset.y;
            veil.style.paddingRight = inset.z;
            veil.style.paddingBottom = inset.w;
            message.style.fontSize = Mathf.Clamp(Screen.height / 32f, 18, 64);
            if (Mouse.current?.leftButton.wasPressedThisFrame == true) Device = Classify(Mouse.current);
            if (Gamepad.current?.buttonSouth.wasPressedThisFrame == true) Device = Classify(Gamepad.current);
            if (Touchscreen.current?.primaryTouch.press.wasPressedThisFrame == true) Device = Classify(Touchscreen.current);
        }

        void Refresh()
        {
            message.text = language.Text(key);
            veil.languageDirection = language.Rtl ? LanguageDirection.RTL : LanguageDirection.LTR;
        }
        public void Fail() { key = "boot.failure"; Refresh(); }
        void OnDestroy()
        {
            if (language != null) language.Changed -= Refresh;
            if (panel) Destroy(panel);
        }
    }
}
