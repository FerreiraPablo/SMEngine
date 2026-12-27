using Engine.Core;
using Engine.World;
using Godot;

namespace Engine.Tests.World;

/// <summary>
/// The world's light: the darkness setting takes every light and glow with it (#4673), and a room's own dark is part of
/// how it plays and is taken whatever the setting is (#4513, #4678).
/// </summary>
public sealed class WorldLightChecks
{
    /// <summary>With the darkness setting at none, a room's own full dark still leaves no light in it, and lights are given nothing.</summary>
    [Check]
    public void AFireflyRoomWithEveryFireflyDeadIsAtItsDarkestAtNoDarkness()
    {
        Node host = new();
        try
        {
            var light = new WorldLight(host) { Darkness = 0, RoomDark = 1 };
            Expect.Equal(0f, light.Left);
            Expect.Equal(0f, light.Given);
        }
        finally
        {
            host.Free();
        }
    }

    /// <summary>With the lighting switched off as a look, a room's own full dark still leaves no light in it.</summary>
    [Check]
    public void AFireflyRoomWithEveryFireflyDeadIsAtItsDarkestWithTheLightsOff()
    {
        Node host = new();
        try
        {
            var light = new WorldLight(host) { RoomDark = 1 };
            light.Switch(Look.Lighting, false);
            Expect.Equal(0f, light.Left);
        }
        finally
        {
            host.Free();
        }
    }

    /// <summary>A game shown within another's picture has its lights to itself: neither's switch reaches the other's, those there already or those that come after.</summary>
    [Check]
    public void AGameShownWithinAnotherHasItsLightsToItself()
    {
        var outer = new GamePicture();
        var inner = new GamePicture();
        try
        {
            TestRunner.Stage.AddChild(outer);
            var outers = new PointLight2D();
            outer.AddChild(outers);
            outer.AddChild(inner);
            var about = new WorldLight(outer);
            var within = new WorldLight(inner);
            var inners = new PointLight2D();
            inner.AddChild(inners);
            Expect.Equal("1 1", $"{about.Lights.Count} {within.Lights.Count}");

            about.Switch(Look.Lighting, false);
            Expect.Equal("False True", $"{outers.Visible} {inners.Visible}", "the lights are switched off in the game about it");
            var later = new PointLight2D();
            inner.AddChild(later);
            Expect.True(later.Visible, "a light that comes into the game within takes that game's switch");
            about.Switch(Look.Lighting, true);
            within.Switch(Look.Lighting, false);
            Expect.Equal("True False False", $"{outers.Visible} {inners.Visible} {later.Visible}", "and in the game within");
        }
        finally
        {
            outer.Free();
        }
    }

    /// <summary>In a room with no dark of its own, lights are given as large a share as the darkness setting, none at 0 and all at 1, and no more than all past that; at 0 the room is fully lit and glows black.</summary>
    [Check]
    public void NoDarknessGivesNoLightAndNoGlowAndTheUsualAndPastItGiveAll()
    {
        Node host = new();
        try
        {
            var light = new WorldLight(host) { Darkness = 0 };
            Expect.Equal(1f, light.Left);
            Expect.Equal(0f, light.Given);
            Expect.Equal(new Color(0, 0, 0), light.Glowing);
            light.Darkness = 0.5f;
            Expect.Equal(0.5f, light.Given);
            light.Darkness = 1;
            Expect.Equal(1f, light.Given);
            light.Darkness = 2;
            Expect.Equal(1f, light.Given);
        }
        finally
        {
            host.Free();
        }
    }
}
