using SCStreamDeck.Services.Input.Native;

namespace SCStreamDeck.Services.Input;

public interface IInputBackend
{
    // Keyboard
    void KeyPress(
        IEnumerable<DirectInputKeyCode> modifiers,
        DirectInputKeyCode key,
        int delayMilliseconds);

    void KeyDown(DirectInputKeyCode key);
    void KeyUp(DirectInputKeyCode key);

    // Mouse buttons
    void MouseButtonClick(VirtualKeyCode button);
    void MouseButtonDown(VirtualKeyCode button);
    void MouseButtonUp(VirtualKeyCode button);

    // Mouse wheel
    void VerticalScroll(int amount);
}
