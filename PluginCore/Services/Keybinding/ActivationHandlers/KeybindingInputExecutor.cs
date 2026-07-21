using SCStreamDeck.Models;
using System.Collections.Concurrent;
using SCStreamDeck.Services.Input;
using SCStreamDeck.Services.Input.Native;

// ReSharper disable SwitchStatementMissingSomeEnumCasesNoDefault
// ReSharper disable SwitchStatementHandlesSomeKnownEnumValuesWithDefault

namespace SCStreamDeck.Services.Keybinding.ActivationHandlers;

internal sealed class KeybindingInputExecutor(
    IInputBackend inputBackend,
    ConcurrentDictionary<string, byte> holdStates,
    ConcurrentDictionary<string, Timer> activationTimers)
    : IInputExecutor
{
    private readonly ConcurrentDictionary<string, Timer> _activationTimers =
        activationTimers ?? throw new ArgumentNullException(nameof(activationTimers));

    private readonly ConcurrentDictionary<string, byte> _holdStates =
        holdStates ?? throw new ArgumentNullException(nameof(holdStates));

    private readonly IInputBackend _inputBackend = inputBackend ?? throw new ArgumentNullException(nameof(inputBackend));

    public bool ExecutePress(ParsedInput input)
    {
        switch (input.Type)
        {
            case InputType.Keyboard:
                (DirectInputKeyCode[] modifiers, DirectInputKeyCode[] keys) =
                    ((DirectInputKeyCode[], DirectInputKeyCode[]))input.Value;

                    foreach (DirectInputKeyCode key in keys)
                    {
                        _inputBackend.KeyPress(modifiers, key, 50);
                    }

                return true;

            case InputType.MouseButton:
                ExecuteMouseButtonClick(input.Value);
                return true;

            case InputType.MouseWheel:
                ExecuteMouseWheelPress(input.Value);
                return true;
        }

        return false;
    }

    public bool ExecutePressNoRepeat(ParsedInput input)
    {
        switch (input.Type)
        {
            case InputType.Keyboard:
                (DirectInputKeyCode[] modifiers, DirectInputKeyCode[] keys) =
                    ((DirectInputKeyCode[], DirectInputKeyCode[]))input.Value;

                    foreach (DirectInputKeyCode key in keys)
                    {
                        _inputBackend.KeyPress(modifiers, key, 50);
                    }

                return true;

            case InputType.MouseButton:
                ExecuteMouseButtonClick(input.Value);
                return true;

            case InputType.MouseWheel:
                ExecuteMouseWheelPress(input.Value);
                return true;

            default:
                return false;
        }
    }

    public bool ExecuteDown(ParsedInput input, string actionKey)
    {
        if (!_holdStates.TryAdd(actionKey, 1))
        {
            return true;
        }

        switch (input.Type)
        {
            case InputType.Keyboard:
                return ExecuteKeyboardDown(input.Value, actionKey);

            case InputType.MouseButton:
                ExecuteMouseButtonDown(input.Value);
                return true;

            case InputType.MouseWheel:
                ExecuteMouseWheelDown(input.Value, actionKey);
                return true;

            default:
                return true;
        }
    }

    public bool ExecuteUp(ParsedInput input, string actionKey)
    {
        if (!_holdStates.TryRemove(actionKey, out _))
        {
            return true;
        }

        if (_activationTimers.TryRemove(actionKey, out Timer? timer))
        {
            timer.Dispose();
        }

        switch (input.Type)
        {
            case InputType.Keyboard:
                return ExecuteKeyboardUp(input.Value);

            case InputType.MouseButton:
                ExecuteMouseButtonUp(input.Value);
                return true;

            case InputType.MouseWheel:
                ReleaseMouseWheelModifiers(input.Value);
                return true;

            default:
                return true;
        }
    }

    public bool ScheduleDelayedPress(ParsedInput input, string actionKey, float delaySeconds)
    {
        CancelExistingTimer(actionKey);

        int delayMs = (int)(delaySeconds * 1000);
        Timer timer = new(_ => ExecutePress(input), null, delayMs, Timeout.Infinite);
        _activationTimers[actionKey] = timer;

        return true;
    }

    public void CancelDelayedPress(string actionKey)
    {
        if (_activationTimers.TryRemove(actionKey, out Timer? timer))
        {
            timer.Dispose();
        }
    }

    public bool ScheduleDelayedHold(ParsedInput input, string actionKey, float delaySeconds)
    {
        CancelExistingTimer(actionKey);

        int delayMs = (int)(delaySeconds * 1000);
        Timer timer = new(_ =>
        {
            ExecuteDown(input, actionKey);
            _activationTimers.TryRemove(actionKey, out Timer? _);
        }, null, delayMs, Timeout.Infinite);
        _activationTimers[actionKey] = timer;

        return true;
    }

    public void CancelDelayedHold(string actionKey)
    {
        if (_activationTimers.TryRemove(actionKey, out Timer? timer))
        {
            timer.Dispose();
        }
    }

    private void PressModifiers(DirectInputKeyCode[] modifiers)
    {
        foreach (DirectInputKeyCode modifier in modifiers)
        {
            _inputBackend.KeyDown(modifier);
        }
    }

    private void ReleaseModifiers(DirectInputKeyCode[] modifiers)
    {
        foreach (DirectInputKeyCode modifier in modifiers.Reverse())
        {
            _inputBackend.KeyUp(modifier);
        }
    }

    private void ExecuteMouseWheelPress(object wheelValue)
    {
        if (wheelValue is ValueTuple<DirectInputKeyCode[], int> wheelWithModifiers)
        {
            (DirectInputKeyCode[] wheelModifiers, int wheelDirection) = wheelWithModifiers;

            PressModifiers(wheelModifiers);
            _inputBackend.VerticalScroll(wheelDirection);
            Thread.Sleep(50);
            ReleaseModifiers(wheelModifiers);
        }
        else
        {
            int wheelDir = (int)wheelValue;
            _inputBackend.VerticalScroll(wheelDir);
        }
    }

    private bool ExecuteKeyboardDown(object keyboardValue, string actionKey)
    {
        (DirectInputKeyCode[] modifiers, DirectInputKeyCode[] keys) =
            ((DirectInputKeyCode[], DirectInputKeyCode[]))keyboardValue;

        if (modifiers.Length > 0)
        {
            PressModifiers(modifiers);

            foreach (DirectInputKeyCode key in keys)
            {
                _inputBackend.KeyDown(key);
            }
        }
        else
        {
            foreach (DirectInputKeyCode key in keys)
            {
                _inputBackend.KeyDown(key);
            }
        }

        return true;
    }

    private void ExecuteMouseWheelDown(object wheelValue, string actionKey)
    {
        if (wheelValue is ValueTuple<DirectInputKeyCode[], int> wheelWithModifiers)
        {
            (DirectInputKeyCode[] wheelModifiers, int wheelDirection) = wheelWithModifiers;

            PressModifiers(wheelModifiers);
            Timer scrollTimer = new(_ => _inputBackend.VerticalScroll(wheelDirection), null, 0, 50);
            _activationTimers[actionKey] = scrollTimer;
        }
        else
        {
            int wheelDir = (int)wheelValue;
            Timer scrollTimer = new(_ => _inputBackend.VerticalScroll(wheelDir), null, 0, 50);
            _activationTimers[actionKey] = scrollTimer;
        }
    }

    private bool ExecuteKeyboardUp(object keyboardValue)
    {
        (DirectInputKeyCode[] modifiers, DirectInputKeyCode[] keys) =
            ((DirectInputKeyCode[], DirectInputKeyCode[]))keyboardValue;

        foreach (DirectInputKeyCode key in keys)
        {
            _inputBackend.KeyUp(key);
        }

        if (modifiers.Length > 0)
        {
            ReleaseModifiers(modifiers);
        }

        return true;
    }

    private void ReleaseMouseWheelModifiers(object wheelValue)
    {
        if (wheelValue is not ValueTuple<DirectInputKeyCode[], int> wheelWithModifiers)
        {
            return;
        }

        (DirectInputKeyCode[] wheelModifiers, _) = wheelWithModifiers;
        ReleaseModifiers(wheelModifiers);
    }

    private void CancelExistingTimer(string actionKey)
    {
        if (_activationTimers.TryRemove(actionKey, out Timer? existingTimer))
        {
            existingTimer.Dispose();
        }
    }

    #region Mouse Button Helpers

    private void ExecuteMouseButtonClick(object mouseValue)
    {
        if (mouseValue is ValueTuple<DirectInputKeyCode[], VirtualKeyCode> mouseWithModifiers)
        {
            (DirectInputKeyCode[] modifiers, VirtualKeyCode btn) = mouseWithModifiers;
            PressModifiers(modifiers);
            Thread.Sleep(20);
            ExecuteMouseButtonClick(btn);
            Thread.Sleep(50);
            ReleaseModifiers(modifiers);
            return;
        }

        ExecuteMouseButtonClick((VirtualKeyCode)mouseValue);
    }

    private void ExecuteMouseButtonClick(VirtualKeyCode button)
    {
        switch (button)
        {
            case VirtualKeyCode.LBUTTON:
                _inputBackend.MouseButtonClick(VirtualKeyCode.LBUTTON);
                break;
            case VirtualKeyCode.RBUTTON:
                _inputBackend.MouseButtonClick(VirtualKeyCode.RBUTTON);
                break;
            case VirtualKeyCode.MBUTTON:
                _inputBackend.MouseButtonClick(VirtualKeyCode.MBUTTON);
                break;
            case VirtualKeyCode.XBUTTON1:
                _inputBackend.MouseButtonClick(VirtualKeyCode.XBUTTON1);
                break;
            case VirtualKeyCode.XBUTTON2:
                _inputBackend.MouseButtonClick(VirtualKeyCode.XBUTTON2);
                break;
        }
    }

    private void ExecuteMouseButtonDown(object mouseValue)
    {
        if (mouseValue is ValueTuple<DirectInputKeyCode[], VirtualKeyCode> mouseWithModifiers)
        {
            (DirectInputKeyCode[] modifiers, VirtualKeyCode btn) = mouseWithModifiers;
            PressModifiers(modifiers);
            Thread.Sleep(20);
            ExecuteMouseButtonDown(btn);
            return;
        }

        ExecuteMouseButtonDown((VirtualKeyCode)mouseValue);
    }

    private void ExecuteMouseButtonDown(VirtualKeyCode button)
    {
        switch (button)
        {
            case VirtualKeyCode.LBUTTON:
                _inputBackend.MouseButtonDown(VirtualKeyCode.LBUTTON);
                break;
            case VirtualKeyCode.RBUTTON:
                _inputBackend.MouseButtonDown(VirtualKeyCode.RBUTTON);
                break;
            case VirtualKeyCode.MBUTTON:
                _inputBackend.MouseButtonDown(VirtualKeyCode.MBUTTON);
                break;
            case VirtualKeyCode.XBUTTON1:
                _inputBackend.MouseButtonDown(VirtualKeyCode.XBUTTON1);
                break;
            case VirtualKeyCode.XBUTTON2:
                _inputBackend.MouseButtonDown(VirtualKeyCode.XBUTTON2);
                break;
        }
    }

    private void ExecuteMouseButtonUp(object mouseValue)
    {
        if (mouseValue is ValueTuple<DirectInputKeyCode[], VirtualKeyCode> mouseWithModifiers)
        {
            (DirectInputKeyCode[] modifiers, VirtualKeyCode btn) = mouseWithModifiers;
            ExecuteMouseButtonUp(btn);
            Thread.Sleep(20);
            ReleaseModifiers(modifiers);
            return;
        }

        ExecuteMouseButtonUp((VirtualKeyCode)mouseValue);
    }

    private void ExecuteMouseButtonUp(VirtualKeyCode button)
    {
        switch (button)
        {
            case VirtualKeyCode.LBUTTON:
                _inputBackend.MouseButtonUp(VirtualKeyCode.LBUTTON);
                break;
            case VirtualKeyCode.RBUTTON:
                _inputBackend.MouseButtonUp(VirtualKeyCode.RBUTTON);
                break;
            case VirtualKeyCode.MBUTTON:
                _inputBackend.MouseButtonUp(VirtualKeyCode.MBUTTON);
                break;
            case VirtualKeyCode.XBUTTON1:
                _inputBackend.MouseButtonUp(VirtualKeyCode.XBUTTON1);
                break;
            case VirtualKeyCode.XBUTTON2:
                _inputBackend.MouseButtonUp(VirtualKeyCode.XBUTTON2);
                break;
        }
    }

    #endregion
}
