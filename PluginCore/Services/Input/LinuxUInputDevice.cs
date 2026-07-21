using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace SCStreamDeck.Services.Input;

internal sealed class LinuxUInputDevice : IDisposable
{
    private const string DevicePath = "/dev/uinput";

    private const int O_WRONLY = 0x0001;
    private const int O_NONBLOCK = 0x0800;

    // ioctl values for Linux x86_64.
    private const ulong UI_DEV_CREATE = 0x5501;
    private const ulong UI_DEV_DESTROY = 0x5502;
    private const ulong UI_DEV_SETUP = 0x405C5503;
    private const ulong UI_SET_EVBIT = 0x40045564;
    private const ulong UI_SET_KEYBIT = 0x40045565;
    private const ulong UI_SET_RELBIT = 0x40045566;

    private const ushort BUS_USB = 0x03;

    private readonly SafeFileHandle _handle;
    private bool _disposed;

    public LinuxUInputDevice()
    {
        int fd = open(DevicePath, O_WRONLY | O_NONBLOCK);

        if (fd < 0)
        {
            ThrowLastError($"Unable to open {DevicePath}");
        }

        _handle = new SafeFileHandle((nint)fd, ownsHandle: true);

        try
        {
            ConfigureDevice(fd);
            CreateDevice(fd);
        }
        catch
        {
            _handle.Dispose();
            throw;
        }
    }

    public void SendKey(ushort code, bool pressed)
    {
        ThrowIfDisposed();

        WriteEvent(
            LinuxInputCodes.EvKey,
            code,
            pressed ? 1 : 0);

        Synchronize();
    }

    public void SendRelative(ushort code, int value)
    {
        ThrowIfDisposed();

        WriteEvent(
            LinuxInputCodes.EvRel,
            code,
            value);

        Synchronize();
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        int fd = (int)_handle.DangerousGetHandle();

        if (!_handle.IsInvalid)
        {
            int destroyResult = ioctl(fd, UI_DEV_DESTROY, 0);

            if (destroyResult < 0)
            {
                // Best-effort cleanup during Dispose.
                // Do not throw from Dispose for a failed destroy ioctl.
            }
        }

        _handle.Dispose();
        _disposed = true;
    }

    private static void ConfigureDevice(int fd)
    {
        // Keyboard and mouse buttons.
        IoctlChecked(fd, UI_SET_EVBIT, LinuxInputCodes.EvKey);

        // Relative events, currently used for mouse wheel.
        IoctlChecked(fd, UI_SET_EVBIT, LinuxInputCodes.EvRel);

        foreach (ushort key in GetSupportedKeys())
        {
            IoctlChecked(fd, UI_SET_KEYBIT, key);
        }

        foreach (ushort button in GetSupportedMouseButtons())
        {
            IoctlChecked(fd, UI_SET_KEYBIT, button);
        }

        IoctlChecked(
            fd,
            UI_SET_RELBIT,
            LinuxInputCodes.RelWheel);
    }

    private static void CreateDevice(int fd)
    {
        UInputSetup setup = new()
        {
            Id = new InputId
            {
                BusType = BUS_USB,
                Vendor = 0x1209,
                Product = 0x5343,
                Version = 1
            },

            Name = "SCStreamDeck Virtual Input",
            FfEffectsMax = 0
        };

        int result = ioctl(fd, UI_DEV_SETUP, ref setup);

        if (result < 0)
        {
            ThrowLastError("UI_DEV_SETUP failed");
        }

        result = ioctl(fd, UI_DEV_CREATE, 0);

        if (result < 0)
        {
            ThrowLastError("UI_DEV_CREATE failed");
        }
        // Give userspace time to discover and initialize the new virtual input device.
        Thread.Sleep(1000);
    }

    private void WriteEvent(
        ushort type,
        ushort code,
        int value)
    {
        int fd = (int)_handle.DangerousGetHandle();

        InputEvent inputEvent = new()
        {
            Time = default,
            Type = type,
            Code = code,
            Value = value
        };

        int size = Marshal.SizeOf<InputEvent>();

        nint buffer = Marshal.AllocHGlobal(size);

        try
        {
            Marshal.StructureToPtr(
                inputEvent,
                buffer,
                fDeleteOld: false);

            nint bytesWritten = write(
                fd,
                buffer,
                (nuint)size);

            if (bytesWritten != size)
            {
                ThrowLastError(
                    $"Failed to write uinput event type={type}, code={code}, value={value}");
            }
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }

    private void Synchronize()
    {
        WriteEvent(
            LinuxInputCodes.EvSyn,
            LinuxInputCodes.SynReport,
            0);
    }

    private static ushort[] GetSupportedKeys() =>
    [
        LinuxInputCodes.KeyEsc,

        LinuxInputCodes.Key1,
        LinuxInputCodes.Key2,
        LinuxInputCodes.Key3,
        LinuxInputCodes.Key4,
        LinuxInputCodes.Key5,
        LinuxInputCodes.Key6,
        LinuxInputCodes.Key7,
        LinuxInputCodes.Key8,
        LinuxInputCodes.Key9,
        LinuxInputCodes.Key0,

        LinuxInputCodes.KeyMinus,
        LinuxInputCodes.KeyEqual,
        LinuxInputCodes.KeyBackspace,
        LinuxInputCodes.KeyTab,

        LinuxInputCodes.KeyQ,
        LinuxInputCodes.KeyW,
        LinuxInputCodes.KeyE,
        LinuxInputCodes.KeyR,
        LinuxInputCodes.KeyT,
        LinuxInputCodes.KeyY,
        LinuxInputCodes.KeyU,
        LinuxInputCodes.KeyI,
        LinuxInputCodes.KeyO,
        LinuxInputCodes.KeyP,

        LinuxInputCodes.KeyLeftBrace,
        LinuxInputCodes.KeyRightBrace,
        LinuxInputCodes.KeyEnter,

        LinuxInputCodes.KeyA,
        LinuxInputCodes.KeyS,
        LinuxInputCodes.KeyD,
        LinuxInputCodes.KeyF,
        LinuxInputCodes.KeyG,
        LinuxInputCodes.KeyH,
        LinuxInputCodes.KeyJ,
        LinuxInputCodes.KeyK,
        LinuxInputCodes.KeyL,

        LinuxInputCodes.KeySemicolon,
        LinuxInputCodes.KeyApostrophe,
        LinuxInputCodes.KeyGrave,
        LinuxInputCodes.KeyBackslash,
        LinuxInputCodes.KeyComma,
        LinuxInputCodes.KeyDot,
        LinuxInputCodes.KeySlash,

        LinuxInputCodes.KeyZ,
        LinuxInputCodes.KeyX,
        LinuxInputCodes.KeyC,
        LinuxInputCodes.KeyV,
        LinuxInputCodes.KeyB,
        LinuxInputCodes.KeyN,
        LinuxInputCodes.KeyM,


        LinuxInputCodes.KeyNumLock,
        LinuxInputCodes.KeyCapsLock,
        LinuxInputCodes.KeyLeftCtrl,
        LinuxInputCodes.KeyLeftShift,
        LinuxInputCodes.KeyLeftAlt,
        LinuxInputCodes.KeyRightShift,


        LinuxInputCodes.KeySpace,
        LinuxInputCodes.KeyF1,
        LinuxInputCodes.KeyF2,
        LinuxInputCodes.KeyF3,
        LinuxInputCodes.KeyF4,
        LinuxInputCodes.KeyF5,
        LinuxInputCodes.KeyF6,
        LinuxInputCodes.KeyF7,
        LinuxInputCodes.KeyF8,
        LinuxInputCodes.KeyF9,
        LinuxInputCodes.KeyF10,
        LinuxInputCodes.KeyF11,
        LinuxInputCodes.KeyF12,

        LinuxInputCodes.KeyKpAsterisk,
        LinuxInputCodes.KeyScrollLock,
        LinuxInputCodes.KeyHome,
        LinuxInputCodes.KeyUp,
        LinuxInputCodes.KeyPageUp,
        LinuxInputCodes.KeyLeft,
        LinuxInputCodes.KeyRight,
        LinuxInputCodes.KeyEnd,
        LinuxInputCodes.KeyDown,
        LinuxInputCodes.KeyPageDown,
        LinuxInputCodes.KeyInsert,
        LinuxInputCodes.KeyDelete,

        LinuxInputCodes.KeyKp7,
        LinuxInputCodes.KeyKp8,
        LinuxInputCodes.KeyKp9,
        LinuxInputCodes.KeyKpMinus,
        LinuxInputCodes.KeyKp4,
        LinuxInputCodes.KeyKp5,
        LinuxInputCodes.KeyKp6,
        LinuxInputCodes.KeyKpPlus,
        LinuxInputCodes.KeyKp1,
        LinuxInputCodes.KeyKp2,
        LinuxInputCodes.KeyKp3,
        LinuxInputCodes.KeyKp0,
        LinuxInputCodes.KeyKpDot,

        LinuxInputCodes.KeyKpEnter,
        LinuxInputCodes.KeyRightCtrl,
        LinuxInputCodes.KeyKpSlash,
        LinuxInputCodes.KeySysRq,
        LinuxInputCodes.KeyRightAlt,

        LinuxInputCodes.KeyPause,
        LinuxInputCodes.KeyLeftMeta,
        LinuxInputCodes.KeyRightMeta,
        LinuxInputCodes.KeyCompose,

    ];

    private static ushort[] GetSupportedMouseButtons() =>
    [
        LinuxInputCodes.BtnLeft,
        LinuxInputCodes.BtnRight,
        LinuxInputCodes.BtnMiddle,
        LinuxInputCodes.BtnSide,
        LinuxInputCodes.BtnExtra
    ];

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(
            _disposed,
            this);
    }

    private static void IoctlChecked(
        int fd,
        ulong request,
        ushort value)
    {
        int result = ioctl(
            fd,
            request,
            value);

        if (result < 0)
        {
            ThrowLastError(
                $"uinput ioctl 0x{request:X} failed for value {value}");
        }
    }

    private static void ThrowLastError(string message)
    {
        int error = Marshal.GetLastPInvokeError();

        throw new IOException(
            $"{message}: {new Win32Exception(error).Message} (errno {error})");
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct TimeVal
    {
        public long Seconds;
        public long Microseconds;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct InputEvent
    {
        public TimeVal Time;
        public ushort Type;
        public ushort Code;
        public int Value;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct InputId
    {
        public ushort BusType;
        public ushort Vendor;
        public ushort Product;
        public ushort Version;
    }

    [StructLayout(
        LayoutKind.Sequential,
        CharSet = CharSet.Ansi)]
        private struct UInputSetup
        {
            public InputId Id;

            [MarshalAs(
                UnmanagedType.ByValTStr,
                SizeConst = 80)]
                public string Name;

                public uint FfEffectsMax;
        }
        [System.Diagnostics.CodeAnalysis.SuppressMessage(
            "Interoperability",
            "CA2101:Specify marshaling for P/Invoke string arguments",
            Justification = "The pathname is a fixed ASCII Linux device path.")]
            [DllImport(
                "libc",
                SetLastError = true,
                CharSet = CharSet.Ansi,
                ExactSpelling = true)]
                private static extern int open(
                    [MarshalAs(UnmanagedType.LPStr)] string pathname,
                                               int flags);

            [DllImport(
                "libc",
                SetLastError = true)]
                private static extern nint write(
                    int fd,
                    nint buffer,
                    nuint count);

                [DllImport(
                    "libc",
                    SetLastError = true)]
                    private static extern int ioctl(
                        int fd,
                        ulong request,
                        ulong value);

                    [DllImport(
                        "libc",
                        SetLastError = true)]
                        private static extern int ioctl(
                            int fd,
                            ulong request,
                            ref UInputSetup setup);
}
