using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;

/// <summary>
/// Prints the name of whatever control triggered input, from any enabled input device.
/// Requires the Input System package (Active Input Handling = Input System Package or Both).
/// </summary>
public class AnyInputLogger : MonoBehaviour
{
    [Tooltip("Also log analog controls (sticks, triggers, mouse movement) in addition to button presses.")]
    [SerializeField] private bool logAnalogControls = false;

    [Tooltip("Minimum change magnitude for analog controls to be logged.")]
    [SerializeField] private float analogThreshold = 0.5f;

    private IDisposable buttonListener;

    private void OnEnable()
    {
        // Fires once per button press on any device (keyboard, mouse, gamepad, XR controllers, ...).
        buttonListener = InputSystem.onAnyButtonPress.Call(PrintControl);

        if (logAnalogControls)
            InputSystem.onEvent += OnInputEvent;
    }

    private void OnDisable()
    {
        buttonListener?.Dispose();
        buttonListener = null;
        InputSystem.onEvent -= OnInputEvent;
    }

    // The method you asked for: prints the name of the control that triggered the input.
    private void PrintControl(InputControl control)
    {
        Debug.Log($"Input: {control.name} | Display: {control.displayName} | " +
                  $"Path: {control.path} | Device: {control.device.displayName}");
    }

    // Optional: catches non-button input such as sticks, triggers and mouse movement.
    private void OnInputEvent(InputEventPtr eventPtr, InputDevice device)
    {
        if (!eventPtr.IsA<StateEvent>() && !eventPtr.IsA<DeltaStateEvent>())
            return;

        foreach (var control in eventPtr.EnumerateChangedControls(device, analogThreshold))
        {
            // Buttons are already handled by onAnyButtonPress.
            if (control is UnityEngine.InputSystem.Controls.ButtonControl)
                continue;

            PrintControl(control);
        }
    }
}
