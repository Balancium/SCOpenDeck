using FluentAssertions;
using Moq;
using SCStreamDeck.Common;
using SCStreamDeck.Models;
using SCStreamDeck.Services.Input;
using SCStreamDeck.Services.Input.Native;
using SCStreamDeck.Services.Keybinding;

namespace Tests.Unit.Services.Keybinding;

public sealed class KeybindingExecutorServiceTests
{
    [Fact]
    public async Task ExecutePressNoRepeatAsync_KeyboardSingleKey_ExecutesDelayedKeyPress()
    {
        KeybindingLoaderService loader = new(new SystemFileSystem());

        Mock<IInputBackend> inputBackend = new(MockBehavior.Strict);
        inputBackend
        .Setup(i => i.KeyPress(
            It.Is<IEnumerable<DirectInputKeyCode>>(m => !m.Any()),
                               DirectInputKeyCode.DikF1,
                               50));

        KeybindingExecutorService service = new(loader, inputBackend.Object);

        bool result = await service.ExecutePressNoRepeatAsync("TestAction", "f1");

        result.Should().BeTrue();

        inputBackend.Verify(
            i => i.KeyPress(
                It.Is<IEnumerable<DirectInputKeyCode>>(m => !m.Any()),
                            DirectInputKeyCode.DikF1,
                            50),
                            Times.Once);
    }

    [Fact]
    public async Task ExecutePressNoRepeatAsync_MouseLeftButton_ExecutesLeftClick()
    {
        KeybindingLoaderService loader = new(new SystemFileSystem());

        Mock<IInputBackend> inputBackend = new(MockBehavior.Strict);
        inputBackend.Setup(
            i => i.MouseButtonClick(VirtualKeyCode.LBUTTON));

        KeybindingExecutorService service = new(loader, inputBackend.Object);

        bool result = await service.ExecutePressNoRepeatAsync(
            "TestAction",
            SCConstants.Input.Mouse.LeftButton);

        result.Should().BeTrue();

        inputBackend.Verify(
            i => i.MouseButtonClick(VirtualKeyCode.LBUTTON),
                            Times.Once);
    }

    [Fact]
    public async Task ExecutePressNoRepeatAsync_MouseWheelUp_ExecutesVerticalScroll()
    {
        KeybindingLoaderService loader = new(new SystemFileSystem());

        Mock<IInputBackend> inputBackend = new(MockBehavior.Strict);
        inputBackend.Setup(i => i.VerticalScroll(1));

        KeybindingExecutorService service = new(loader, inputBackend.Object);

        bool result = await service.ExecutePressNoRepeatAsync(
            "TestAction",
            SCConstants.Input.Mouse.WheelUp);

        result.Should().BeTrue();

        inputBackend.Verify(
            i => i.VerticalScroll(1),
                            Times.Once);
    }

    [Fact]
    public async Task ExecutePressNoRepeatAsync_MouseWheelDown_ExecutesVerticalScroll()
    {
        KeybindingLoaderService loader = new(new SystemFileSystem());

        Mock<IInputBackend> inputBackend = new(MockBehavior.Strict);
        inputBackend.Setup(i => i.VerticalScroll(-1));

        KeybindingExecutorService service = new(loader, inputBackend.Object);

        bool result = await service.ExecutePressNoRepeatAsync(
            "TestAction",
            SCConstants.Input.Mouse.WheelDown);

        result.Should().BeTrue();

        inputBackend.Verify(
            i => i.VerticalScroll(-1),
                            Times.Once);
    }

    [Fact]
    public async Task ExecutePressNoRepeatAsync_InvalidBinding_ReturnsFalse_AndDoesNotExecute()
    {
        KeybindingLoaderService loader = new(new SystemFileSystem());

        Mock<IInputBackend> inputBackend = new(MockBehavior.Strict);

        KeybindingExecutorService service =
        new(loader, inputBackend.Object);

        bool result = await service.ExecutePressNoRepeatAsync(
            "TestAction",
            "$$invalid$$");

        result.Should().BeFalse();
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsFalse_WhenContextInvalid()
    {
        KeybindingLoaderService loader = new(new SystemFileSystem());

        KeybindingExecutorService service =
        new(loader, Mock.Of<IInputBackend>());

        KeybindingExecutionContext context = new()
        {
            ActionName = string.Empty,
            Binding = string.Empty,
            ActivationMode = ActivationMode.press,
            IsKeyDown = true
        };

        bool result = await service.ExecuteAsync(context);

        result.Should().BeFalse();
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsFalse_WhenParseFails()
    {
        KeybindingLoaderService loader = new(new SystemFileSystem());

        KeybindingExecutorService service =
        new(loader, Mock.Of<IInputBackend>());

        KeybindingExecutionContext context = new()
        {
            ActionName = "TestAction",
            Binding = "$$invalid$$",
            ActivationMode = ActivationMode.press,
            IsKeyDown = true
        };

        bool result = await service.ExecuteAsync(context);

        result.Should().BeFalse();
    }

    [Fact]
    public async Task ExecuteAsync_ExecutesPressUsingMetadata()
    {
        KeybindingLoaderService loader = new(new SystemFileSystem());

        Mock<IInputBackend> inputBackend = new();

        inputBackend
        .Setup(i => i.KeyPress(
            It.Is<IEnumerable<DirectInputKeyCode>>(m => !m.Any()),
                               DirectInputKeyCode.DikF1,
                               50));

        KeybindingExecutorService service =
        new(loader, inputBackend.Object);

        KeybindingExecutionContext context = new()
        {
            ActionName = "TestAction",
            Binding = "F1",
            ActivationMode = ActivationMode.press,
            IsKeyDown = true
        };

        bool result = await service.ExecuteAsync(context);

        result.Should().BeTrue();

        inputBackend.Verify(
            i => i.KeyPress(
                It.Is<IEnumerable<DirectInputKeyCode>>(m => !m.Any()),
                            DirectInputKeyCode.DikF1,
                            50),
                            Times.Once);
    }

    [Fact]
    public void Constructor_ThrowsArgumentNullException_WhenLoaderServiceIsNull()
    {
        Action act = () =>
        new KeybindingExecutorService(
            null!,
            Mock.Of<IInputBackend>());

        act.Should()
        .Throw<ArgumentNullException>()
        .WithParameterName("loaderService");
    }

    [Fact]
    public void Constructor_ThrowsArgumentNullException_WhenInputBackendIsNull()
    {
        KeybindingLoaderService loader = new(new SystemFileSystem());

        Action act = () =>
        new KeybindingExecutorService(loader, null!);

        act.Should()
        .Throw<ArgumentNullException>()
        .WithParameterName("inputBackend");
    }

    [Fact]
    public async Task ExecuteAsync_ThrowsArgumentNullException_WhenContextIsNull()
    {
        KeybindingLoaderService loader = new(new SystemFileSystem());

        KeybindingExecutorService service =
        new(loader, Mock.Of<IInputBackend>());

        Func<Task> act =
        async () => await service.ExecuteAsync(null!);

        await act.Should()
        .ThrowAsync<ArgumentNullException>()
        .WithParameterName("context");
    }

    [Fact]
    public void Dispose_CanBeCalledMultipleTimes()
    {
        KeybindingLoaderService loader = new(new SystemFileSystem());

        KeybindingExecutorService service =
        new(loader, Mock.Of<IInputBackend>());

        Action act = () =>
        {
            service.Dispose();
            service.Dispose();
        };

        act.Should().NotThrow();
    }
}
