using SCStreamDeck.Services.Input.Native;

namespace SCStreamDeck.Services.Input;

public sealed class LinuxUInputBackend : IInputBackend, IDisposable
{
    private readonly LinuxUInputDevice _device = new();

    public void KeyPress(
        IEnumerable<DirectInputKeyCode> modifiers,
        DirectInputKeyCode key,
        int delayMilliseconds)
    {
        DirectInputKeyCode[] modifierArray =
        modifiers.ToArray();

        foreach (DirectInputKeyCode modifier in modifierArray)
        {
            KeyDown(modifier);
        }

        KeyDown(key);

        if (delayMilliseconds > 0)
        {
            Thread.Sleep(delayMilliseconds);
        }

        KeyUp(key);

        foreach (DirectInputKeyCode modifier in modifierArray.Reverse())
        {
            KeyUp(modifier);
        }
    }

    public void KeyDown(DirectInputKeyCode key)
    {
        ushort linuxKey =
        LinuxKeyCodeMapper.Map(key);

        _device.SendKey(
            linuxKey,
            pressed: true);
    }

    public void KeyUp(DirectInputKeyCode key)
    {
        ushort linuxKey =
        LinuxKeyCodeMapper.Map(key);

        _device.SendKey(
            linuxKey,
            pressed: false);
    }

    public void MouseButtonClick(
        VirtualKeyCode button)
    {
        MouseButtonDown(button);

        Thread.Sleep(20);

        MouseButtonUp(button);
    }

    public void MouseButtonDown(
        VirtualKeyCode button)
    {
        ushort linuxButton =
        MapMouseButton(button);

        _device.SendKey(
            linuxButton,
            pressed: true);
    }

    public void MouseButtonUp(
        VirtualKeyCode button)
    {
        ushort linuxButton =
        MapMouseButton(button);

        _device.SendKey(
            linuxButton,
            pressed: false);
    }

    public void VerticalScroll(int amount)
    {
        _device.SendRelative(
            LinuxInputCodes.RelWheel,
            amount);
    }

    public void Dispose()
    {
        _device.Dispose();
    }

    private static ushort MapMouseButton(
        VirtualKeyCode button) =>
        button switch
        {
            VirtualKeyCode.LBUTTON =>
            LinuxInputCodes.BtnLeft,

            VirtualKeyCode.RBUTTON =>
            LinuxInputCodes.BtnRight,

            VirtualKeyCode.MBUTTON =>
            LinuxInputCodes.BtnMiddle,

            VirtualKeyCode.XBUTTON1 =>
            LinuxInputCodes.BtnSide,

            VirtualKeyCode.XBUTTON2 =>
            LinuxInputCodes.BtnExtra,

            _ => throw new NotSupportedException(
                $"Mouse button '{button}' does not have a Linux evdev mapping.")
        };
}
