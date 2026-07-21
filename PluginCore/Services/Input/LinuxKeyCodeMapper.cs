using SCStreamDeck.Services.Input.Native;

namespace SCStreamDeck.Services.Input;

internal static class LinuxKeyCodeMapper
{
    public static ushort Map(DirectInputKeyCode key) =>
    key switch
    {
        DirectInputKeyCode.DikA => LinuxInputCodes.KeyA,
        DirectInputKeyCode.DikB => LinuxInputCodes.KeyB,
        DirectInputKeyCode.DikC => LinuxInputCodes.KeyC,
        DirectInputKeyCode.DikD => LinuxInputCodes.KeyD,
        DirectInputKeyCode.DikE => LinuxInputCodes.KeyE,
        DirectInputKeyCode.DikF => LinuxInputCodes.KeyF,
        DirectInputKeyCode.DikG => LinuxInputCodes.KeyG,
        DirectInputKeyCode.DikH => LinuxInputCodes.KeyH,
        DirectInputKeyCode.DikI => LinuxInputCodes.KeyI,
        DirectInputKeyCode.DikJ => LinuxInputCodes.KeyJ,
        DirectInputKeyCode.DikK => LinuxInputCodes.KeyK,
        DirectInputKeyCode.DikL => LinuxInputCodes.KeyL,
        DirectInputKeyCode.DikM => LinuxInputCodes.KeyM,
        DirectInputKeyCode.DikN => LinuxInputCodes.KeyN,
        DirectInputKeyCode.DikO => LinuxInputCodes.KeyO,
        DirectInputKeyCode.DikP => LinuxInputCodes.KeyP,
        DirectInputKeyCode.DikQ => LinuxInputCodes.KeyQ,
        DirectInputKeyCode.DikR => LinuxInputCodes.KeyR,
        DirectInputKeyCode.DikS => LinuxInputCodes.KeyS,
        DirectInputKeyCode.DikT => LinuxInputCodes.KeyT,
        DirectInputKeyCode.DikU => LinuxInputCodes.KeyU,
        DirectInputKeyCode.DikV => LinuxInputCodes.KeyV,
        DirectInputKeyCode.DikW => LinuxInputCodes.KeyW,
        DirectInputKeyCode.DikX => LinuxInputCodes.KeyX,
        DirectInputKeyCode.DikY => LinuxInputCodes.KeyY,
        DirectInputKeyCode.DikZ => LinuxInputCodes.KeyZ,

        DirectInputKeyCode.DikLcontrol => LinuxInputCodes.KeyLeftCtrl,
        DirectInputKeyCode.DikLshift => LinuxInputCodes.KeyLeftShift,
        DirectInputKeyCode.DikLalt => LinuxInputCodes.KeyLeftAlt,

        DirectInputKeyCode.DikSpace => LinuxInputCodes.KeySpace,
        DirectInputKeyCode.DikF1 => LinuxInputCodes.KeyF1,

        DirectInputKeyCode.DikEscape => LinuxInputCodes.KeyEsc,

        DirectInputKeyCode.DikMinus => LinuxInputCodes.KeyMinus,
        DirectInputKeyCode.DikEquals => LinuxInputCodes.KeyEqual,
        DirectInputKeyCode.DikBackspace => LinuxInputCodes.KeyBackspace,
        DirectInputKeyCode.DikTab => LinuxInputCodes.KeyTab,

        DirectInputKeyCode.DikLbracket => LinuxInputCodes.KeyLeftBrace,
        DirectInputKeyCode.DikRbracket => LinuxInputCodes.KeyRightBrace,
        DirectInputKeyCode.DikReturn => LinuxInputCodes.KeyEnter,

        DirectInputKeyCode.DikSemicolon => LinuxInputCodes.KeySemicolon,
        DirectInputKeyCode.DikApostrophe => LinuxInputCodes.KeyApostrophe,
        DirectInputKeyCode.DikGrave => LinuxInputCodes.KeyGrave,
        DirectInputKeyCode.DikBackslash => LinuxInputCodes.KeyBackslash,
        DirectInputKeyCode.DikComma => LinuxInputCodes.KeyComma,
        DirectInputKeyCode.DikPeriod => LinuxInputCodes.KeyDot,
        DirectInputKeyCode.DikSlash => LinuxInputCodes.KeySlash,

        DirectInputKeyCode.DikRshift => LinuxInputCodes.KeyRightShift,
        DirectInputKeyCode.DikMultiply => LinuxInputCodes.KeyKpAsterisk,

        DirectInputKeyCode.DikCapital => LinuxInputCodes.KeyCapsLock,

        DirectInputKeyCode.DikF2 => LinuxInputCodes.KeyF2,
        DirectInputKeyCode.DikF3 => LinuxInputCodes.KeyF3,
        DirectInputKeyCode.DikF4 => LinuxInputCodes.KeyF4,
        DirectInputKeyCode.DikF5 => LinuxInputCodes.KeyF5,
        DirectInputKeyCode.DikF6 => LinuxInputCodes.KeyF6,
        DirectInputKeyCode.DikF7 => LinuxInputCodes.KeyF7,
        DirectInputKeyCode.DikF8 => LinuxInputCodes.KeyF8,
        DirectInputKeyCode.DikF9 => LinuxInputCodes.KeyF9,
        DirectInputKeyCode.DikF10 => LinuxInputCodes.KeyF10,
        DirectInputKeyCode.DikF11 => LinuxInputCodes.KeyF11,
        DirectInputKeyCode.DikF12 => LinuxInputCodes.KeyF12,

        DirectInputKeyCode.DikNumlock => LinuxInputCodes.KeyNumLock,
        DirectInputKeyCode.DikScroll => LinuxInputCodes.KeyScrollLock,

        DirectInputKeyCode.DikNumpad7 => LinuxInputCodes.KeyKp7,
        DirectInputKeyCode.DikNumpad8 => LinuxInputCodes.KeyKp8,
        DirectInputKeyCode.DikNumpad9 => LinuxInputCodes.KeyKp9,
        DirectInputKeyCode.DikSubtract => LinuxInputCodes.KeyKpMinus,
        DirectInputKeyCode.DikNumpad4 => LinuxInputCodes.KeyKp4,
        DirectInputKeyCode.DikNumpad5 => LinuxInputCodes.KeyKp5,
        DirectInputKeyCode.DikNumpad6 => LinuxInputCodes.KeyKp6,
        DirectInputKeyCode.DikAdd => LinuxInputCodes.KeyKpPlus,
        DirectInputKeyCode.DikNumpad1 => LinuxInputCodes.KeyKp1,
        DirectInputKeyCode.DikNumpad2 => LinuxInputCodes.KeyKp2,
        DirectInputKeyCode.DikNumpad3 => LinuxInputCodes.KeyKp3,
        DirectInputKeyCode.DikNumpad0 => LinuxInputCodes.KeyKp0,
        DirectInputKeyCode.DikDecimal => LinuxInputCodes.KeyKpDot,

        DirectInputKeyCode.DikNumpadenter => LinuxInputCodes.KeyKpEnter,
        DirectInputKeyCode.DikRcontrol => LinuxInputCodes.KeyRightCtrl,
        DirectInputKeyCode.DikDivide => LinuxInputCodes.KeyKpSlash,
        DirectInputKeyCode.DikSysrq => LinuxInputCodes.KeySysRq,
        DirectInputKeyCode.DikRalt => LinuxInputCodes.KeyRightAlt,

        DirectInputKeyCode.DikHome => LinuxInputCodes.KeyHome,
        DirectInputKeyCode.DikUp => LinuxInputCodes.KeyUp,
        DirectInputKeyCode.DikPageUp => LinuxInputCodes.KeyPageUp,
        DirectInputKeyCode.DikLeft => LinuxInputCodes.KeyLeft,
        DirectInputKeyCode.DikRight => LinuxInputCodes.KeyRight,
        DirectInputKeyCode.DikEnd => LinuxInputCodes.KeyEnd,
        DirectInputKeyCode.DikDown => LinuxInputCodes.KeyDown,
        DirectInputKeyCode.DikPageDown => LinuxInputCodes.KeyPageDown,
        DirectInputKeyCode.DikInsert => LinuxInputCodes.KeyInsert,
        DirectInputKeyCode.DikDelete => LinuxInputCodes.KeyDelete,

        DirectInputKeyCode.DikPause => LinuxInputCodes.KeyPause,
        DirectInputKeyCode.DikLwin => LinuxInputCodes.KeyLeftMeta,
        DirectInputKeyCode.DikRwin => LinuxInputCodes.KeyRightMeta,
        DirectInputKeyCode.DikApps => LinuxInputCodes.KeyCompose,


        _ => throw new NotSupportedException(
            $"DirectInput key '{key}' does not yet have a Linux evdev mapping.")
    };
}
