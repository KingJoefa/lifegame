// Hand-written signatures for packages that are not on nuget.org. Only what the game calls.
// Compiling against these catches C# errors. It does not prove these members exist in Unity 6.3.
#pragma warning disable
using System;
using System.Collections.Generic;

namespace UnityEngine.UI
{
    public class Graphic : EventSystems.UIBehaviour { public virtual Color color { get; set; } public virtual bool raycastTarget { get; set; } }
    public class Image : Graphic { }
    public class Text : Graphic
    {
        public Font font { get; set; } public string text { get; set; } public int fontSize { get; set; }
        public TextAnchor alignment { get; set; }
        public HorizontalWrapMode horizontalOverflow { get; set; } public VerticalWrapMode verticalOverflow { get; set; }
    }
    public class Selectable : EventSystems.UIBehaviour { public Graphic targetGraphic { get; set; } }
    public class Button : Selectable
    {
        public class ButtonClickedEvent : Events.UnityEvent { }
        public ButtonClickedEvent onClick { get; set; }
    }
    public class Outline : EventSystems.UIBehaviour { public Color effectColor { get; set; } public Vector2 effectDistance { get; set; } }
    public class GraphicRaycaster : EventSystems.UIBehaviour { }
    public class CanvasScaler : EventSystems.UIBehaviour
    {
        public enum ScaleMode { ConstantPixelSize, ScaleWithScreenSize, ConstantPhysicalSize }
        public enum ScreenMatchMode { MatchWidthOrHeight, Expand, Shrink }
        public ScaleMode uiScaleMode { get; set; } public Vector2 referenceResolution { get; set; }
        public ScreenMatchMode screenMatchMode { get; set; }
    }
}
namespace UnityEngine.EventSystems
{
    public abstract class UIBehaviour : MonoBehaviour { }
    public class EventSystem : UIBehaviour
    {
        public static EventSystem current { get; set; }
        public GameObject currentSelectedGameObject => null;
        public void SetSelectedGameObject(GameObject selected) { }
    }
}
namespace UnityEngine.InputSystem
{
    public enum InputActionType { Value, Button, PassThrough }
    public class InputControl { public string displayName { get; } public InputDevice device { get; } }
    public class InputDevice : InputControl { }
    public class Gamepad : InputDevice { public InputControl buttonSouth { get; } }
    public sealed class InputAction : IDisposable
    {
        public struct CallbackContext { public InputControl control => null; }
        public InputAction(string name = null, InputActionType type = default, string binding = null,
            string interactions = null, string processors = null, string expectedControlType = null) { }
        public event Action<CallbackContext> performed;
        public T ReadValue<T>() where T : struct => default;
        public bool WasPressedThisFrame() => false;
        public bool IsPressed() => false;
        public void Enable() { }
        public void Dispose() { }
    }
    public static class InputActionSetupExtensions
    {
        public struct BindingSyntax { public BindingSyntax WithProcessor(string processor) => this; }
        public struct CompositeSyntax { public CompositeSyntax With(string name, string binding, string groups = null, string processors = null) => this; }
        public static BindingSyntax AddBinding(this InputAction action, string path, string interactions = null,
            string processors = null, string groups = null) => default;
        public static CompositeSyntax AddCompositeBinding(this InputAction action, string composite,
            string interactions = null, string processors = null) => default;
    }
}
namespace UnityEngine.InputSystem.UI
{
    public class InputSystemUIInputModule : EventSystems.UIBehaviour { public void AssignDefaultActions() { } }
}
