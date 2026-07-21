using FluentAssertions;
using Moq;
using SCStreamDeck.Models;
using SCStreamDeck.Services.Keybinding.ActivationHandlers;
using System.Collections.Concurrent;
using SCStreamDeck.Services.Input;
using SCStreamDeck.Services.Input.Native;

namespace Tests.Unit.Services.Keybinding.ActivationHandlers;

public sealed class KeybindingInputExecutorTests
{
    [Fact]
    public void ExecutePress_Keyboard_NoModifiers_UsesDelayedKeyPress()
    {
        (KeybindingInputExecutor executor, Mock<IInputBackend> inputBackend)
        = CreateExecutor();

        ParsedInput input = new()
        {
            Type = InputType.Keyboard,
            Value = (Array.Empty<DirectInputKeyCode>(), new[] { DirectInputKeyCode.DikF1 })
        };

        inputBackend
        .Setup(i => i.KeyPress(
            It.Is<IEnumerable<DirectInputKeyCode>>(m => !m.Any()),
                               DirectInputKeyCode.DikF1,
                               50));

        executor.ExecutePress(input).Should().BeTrue();

        inputBackend.Verify(
            i => i.KeyPress(
                It.Is<IEnumerable<DirectInputKeyCode>>(m => !m.Any()),
                            DirectInputKeyCode.DikF1,
                            50),
                            Times.Once);
    }

    [Fact]
    public void ExecutePress_Keyboard_WithModifiers_UsesDelayedModifiedKeyStroke()
    {
        (KeybindingInputExecutor executor, Mock<IInputBackend> inputBackend)
        = CreateExecutor();

        DirectInputKeyCode[] modifiers = [DirectInputKeyCode.DikLcontrol, DirectInputKeyCode.DikLalt];
        ParsedInput input = new() { Type = InputType.Keyboard, Value = (modifiers, new[] { DirectInputKeyCode.DikC }) };

        inputBackend
        .Setup(i => i.KeyPress(
            It.Is<IEnumerable<DirectInputKeyCode>>(
                m => m.SequenceEqual(modifiers)),
                               DirectInputKeyCode.DikC,
                               50));

        executor.ExecutePress(input).Should().BeTrue();

        inputBackend.Verify(
            i => i.KeyPress(
                It.Is<IEnumerable<DirectInputKeyCode>>(
                    m => m.SequenceEqual(modifiers)),
                            DirectInputKeyCode.DikC,
                            50),
                            Times.Once);
    }

    [Fact]
    public void ExecutePressNoRepeat_Keyboard_WithModifiers_UsesDelayedModifiedKeyStroke()
    {
        (KeybindingInputExecutor executor, Mock<IInputBackend> inputBackend)
        = CreateExecutor();

        DirectInputKeyCode[] modifiers = [DirectInputKeyCode.DikLalt];
        ParsedInput input = new() { Type = InputType.Keyboard, Value = (modifiers, new[] { DirectInputKeyCode.DikC }) };

        inputBackend
        .Setup(i => i.KeyPress(
            It.Is<IEnumerable<DirectInputKeyCode>>(
                m => m.SequenceEqual(modifiers)),
                               DirectInputKeyCode.DikC,
                               50));

        executor.ExecutePressNoRepeat(input).Should().BeTrue();

        inputBackend.Verify(
            i => i.KeyPress(
                It.Is<IEnumerable<DirectInputKeyCode>>(
                    m => m.SequenceEqual(modifiers)),
                            DirectInputKeyCode.DikC,
                            50),
                            Times.Once);
    }

    [Fact]
    public void ExecutePressNoRepeat_MouseButton_LeftButton_InvokesMouseClick()
    {
        (KeybindingInputExecutor executor, Mock<IInputBackend> inputBackend)
        = CreateExecutor();

        ParsedInput input = new() { Type = InputType.MouseButton, Value = VirtualKeyCode.LBUTTON };

        inputBackend
        .Setup(i => i.MouseButtonClick(VirtualKeyCode.LBUTTON));

        executor.ExecutePressNoRepeat(input).Should().BeTrue();

        inputBackend.Verify(
            i => i.MouseButtonClick(VirtualKeyCode.LBUTTON),
                            Times.Once);
    }

    [Fact]
    public void ExecutePress_MouseButton_MiddleButton_InvokesMouseClick()
    {
        (KeybindingInputExecutor executor, Mock<IInputBackend> inputBackend)
        = CreateExecutor();

        ParsedInput input = new() { Type = InputType.MouseButton, Value = VirtualKeyCode.MBUTTON };

        inputBackend
        .Setup(i => i.MouseButtonClick(VirtualKeyCode.MBUTTON));

        executor.ExecutePress(input).Should().BeTrue();

        inputBackend.Verify(
            i => i.MouseButtonClick(VirtualKeyCode.MBUTTON),
                            Times.Once);
    }

    [Fact]
    public void ExecutePressNoRepeat_MouseButton_WithModifiers_PressesAndReleasesModifiersAroundClick()
    {
        (KeybindingInputExecutor executor, Mock<IInputBackend> inputBackend) =
        CreateExecutor();

        DirectInputKeyCode[] modifiers = [DirectInputKeyCode.DikLshift];

        ParsedInput input = new()
        {
            Type = InputType.MouseButton,
            Value = (modifiers, VirtualKeyCode.MBUTTON)
        };

        MockSequence sequence = new();

        inputBackend
        .InSequence(sequence)
        .Setup(i => i.KeyDown(DirectInputKeyCode.DikLshift));

        inputBackend
        .InSequence(sequence)
        .Setup(i => i.MouseButtonClick(VirtualKeyCode.MBUTTON));

        inputBackend
        .InSequence(sequence)
        .Setup(i => i.KeyUp(DirectInputKeyCode.DikLshift));

        executor.ExecutePressNoRepeat(input).Should().BeTrue();

        inputBackend.Verify(
            i => i.KeyDown(DirectInputKeyCode.DikLshift),
                            Times.Once);

        inputBackend.Verify(
            i => i.MouseButtonClick(VirtualKeyCode.MBUTTON),
                            Times.Once);

        inputBackend.Verify(
            i => i.KeyUp(DirectInputKeyCode.DikLshift),
                            Times.Once);
    }

    [Fact]
    public void ExecuteDownUp_MouseButton_IsIdempotent_PerActionKey()
    {
        (KeybindingInputExecutor executor, Mock<IInputBackend> inputBackend) =
        CreateExecutor();

        ParsedInput input = new()
        {
            Type = InputType.MouseButton,
            Value = VirtualKeyCode.LBUTTON
        };

        inputBackend.Setup(i => i.MouseButtonDown(VirtualKeyCode.LBUTTON));
        inputBackend.Setup(i => i.MouseButtonUp(VirtualKeyCode.LBUTTON));

        executor.ExecuteDown(input, "Action").Should().BeTrue();
        executor.ExecuteDown(input, "Action").Should().BeTrue();
        executor.ExecuteUp(input, "Action").Should().BeTrue();
        executor.ExecuteUp(input, "Action").Should().BeTrue();

        inputBackend.Verify(
            i => i.MouseButtonDown(VirtualKeyCode.LBUTTON),
                            Times.Once);

        inputBackend.Verify(
            i => i.MouseButtonUp(VirtualKeyCode.LBUTTON),
                            Times.Once);
    }

    [Fact]
    public void ExecuteDownUp_Keyboard_NoModifiers_CallsKeyDownAndUp_AndRemovesTimer()
    {
        (KeybindingInputExecutor executor, Mock<IInputBackend> inputBackend) =
        CreateExecutor();

        ParsedInput input = new()
        {
            Type = InputType.Keyboard,
            Value = (
                Array.Empty<DirectInputKeyCode>(),
                     new[] { DirectInputKeyCode.DikF1 })
        };

        inputBackend.Setup(i => i.KeyDown(DirectInputKeyCode.DikF1));
        inputBackend.Setup(i => i.KeyUp(DirectInputKeyCode.DikF1));

        executor.ExecuteDown(input, "Action").Should().BeTrue();

        // Ensure ExecuteUp removes and disposes any outstanding timer.
        executor.ScheduleDelayedPress(
            new ParsedInput
            {
                Type = InputType.Keyboard,
                Value = input.Value
            },
            "Action",
            10);

        executor.ExecuteUp(input, "Action").Should().BeTrue();

        inputBackend.Verify(
            i => i.KeyDown(DirectInputKeyCode.DikF1),
                            Times.Once);

        inputBackend.Verify(
            i => i.KeyUp(DirectInputKeyCode.DikF1),
                            Times.Once);
    }

    [Fact]
    public void ExecuteDownUp_Keyboard_WithModifiers_HoldsKeyDown_NoRepeat_AndReleasesKeysThenModifiers()
    {
        (KeybindingInputExecutor executor, Mock<IInputBackend> inputBackend) =
        CreateExecutor();

        DirectInputKeyCode[] modifiers =
        [
            DirectInputKeyCode.DikLalt
        ];

        DirectInputKeyCode[] keys =
        [
            DirectInputKeyCode.DikAdd
        ];

        ParsedInput input = new()
        {
            Type = InputType.Keyboard,
            Value = (modifiers, keys)
        };

        MockSequence sequence = new();

        inputBackend
        .InSequence(sequence)
        .Setup(i => i.KeyDown(DirectInputKeyCode.DikLalt));

        inputBackend
        .InSequence(sequence)
        .Setup(i => i.KeyDown(DirectInputKeyCode.DikAdd));

        inputBackend
        .InSequence(sequence)
        .Setup(i => i.KeyUp(DirectInputKeyCode.DikAdd));

        inputBackend
        .InSequence(sequence)
        .Setup(i => i.KeyUp(DirectInputKeyCode.DikLalt));

        executor.ExecuteDown(input, "Action").Should().BeTrue();
        executor.ExecuteUp(input, "Action").Should().BeTrue();

        inputBackend.Verify(
            i => i.KeyPress(
                It.IsAny<IEnumerable<DirectInputKeyCode>>(),
                            It.IsAny<DirectInputKeyCode>(),
                            It.IsAny<int>()),
                            Times.Never);

        inputBackend.Verify(
            i => i.KeyDown(DirectInputKeyCode.DikLalt),
                            Times.Once);

        inputBackend.Verify(
            i => i.KeyDown(DirectInputKeyCode.DikAdd),
                            Times.Once);

        inputBackend.Verify(
            i => i.KeyUp(DirectInputKeyCode.DikAdd),
                            Times.Once);

        inputBackend.Verify(
            i => i.KeyUp(DirectInputKeyCode.DikLalt),
                            Times.Once);
    }


    private static (KeybindingInputExecutor Executor, Mock<IInputBackend> InputBackend)
        CreateExecutor()
    {
        Mock<IInputBackend> inputBackend = new(MockBehavior.Strict);

        ConcurrentDictionary<string, byte> holdStates = new(StringComparer.OrdinalIgnoreCase);
        ConcurrentDictionary<string, Timer> activationTimers = new(StringComparer.OrdinalIgnoreCase);

        KeybindingInputExecutor executor = new(inputBackend.Object, holdStates, activationTimers);
        return (executor, inputBackend);
    }
}
