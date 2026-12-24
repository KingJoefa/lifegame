using System;
using UnityEngine.InputSystem;

namespace LifeGame.Unity
{
    /// <summary>Left, right, one button, and back. Menus use the Input System's default UI actions.</summary>
    public sealed class GameInput : IDisposable
    {
        private readonly InputAction _move = new InputAction("Move", InputActionType.Value);
        private readonly InputAction _use = new InputAction("Use", InputActionType.Button);
        private readonly InputAction _back = new InputAction("Back", InputActionType.Button);

        public float Axis => _move.ReadValue<float>();
        public bool UsePressed => _use.WasPressedThisFrame();
        public bool UseHeld => _use.IsPressed();
        public bool BackPressed => _back.WasPressedThisFrame();
        /// <summary>Name of the button on whatever was used last.</summary>
        public string UseName { get; private set; } = "E";

        public GameInput()
        {
            _move.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/a").With("Positive", "<Keyboard>/d");
            _move.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/leftArrow").With("Positive", "<Keyboard>/rightArrow");
            _move.AddCompositeBinding("1DAxis")
                .With("Negative", "<Gamepad>/dpad/left").With("Positive", "<Gamepad>/dpad/right");
            _move.AddBinding("<Gamepad>/leftStick/x").WithProcessor("axisDeadzone(min=0.2)");
            _use.AddBinding("<Keyboard>/e");
            _use.AddBinding("<Keyboard>/space");
            _use.AddBinding("<Keyboard>/enter");
            _use.AddBinding("<Gamepad>/buttonSouth");
            _back.AddBinding("<Keyboard>/escape");
            _back.AddBinding("<Gamepad>/start");

            _move.performed += NoteDevice;
            _use.performed += NoteDevice;
            _move.Enable();
            _use.Enable();
            _back.Enable();
        }

        private void NoteDevice(InputAction.CallbackContext context) =>
            UseName = context.control.device is Gamepad pad ? pad.buttonSouth.displayName : "E";

        public void Dispose()
        {
            _move.Dispose();
            _use.Dispose();
            _back.Dispose();
        }
    }
}
