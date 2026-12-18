using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using RobotRescue.Core.Levels;

namespace RobotRescue;

/// <summary>
/// The map of Home Rock: the map picture, the station, the five places on a path, fog over every place whose
/// robot is not rescued, a stuck robot or a rescued sign at each place, and the path lit up to the last
/// rescue. Places come from the core (<see cref="HomeRockProgress.Places"/>); this view only draws them and
/// reports a tap on a place.
/// </summary>
public partial class MapView : Control
{
    /// <summary>The shape of the map picture, 756 by 1344.</summary>
    private const float MapAspect = 756f / 1344f;

    /// <summary>Where the station and the five places sit on the map picture, as a fraction of its width and height.</summary>
    private static readonly Vector2 Station = new(0.40f, 0.885f);

    private static readonly Dictionary<string, Vector2> Spots = new()
    {
        ["crash-crater"] = new(0.25f, 0.715f),
        ["cargo-field"] = new(0.40f, 0.575f),
        ["gate-caves"] = new(0.615f, 0.445f),
        ["boulder-ridge"] = new(0.32f, 0.315f),
        ["fog-hollow"] = new(0.635f, 0.15f),
    };

    private IReadOnlyList<PlaceState> _places = [];
    private double _time;

    public event Action<PlaceState>? PlaceTapped;

    public IReadOnlyList<PlaceState> Places
    {
        get => _places;
        set
        {
            _places = value;
            QueueRedraw();
        }
    }

    public override void _Process(double delta)
    {
        _time += delta;
        QueueRedraw();   // the next place pulses
    }

    public override void _Notification(int what)
    {
        if (what == NotificationTranslationChanged)
        {
            QueueRedraw();
        }
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click)
        {
            return;
        }
        var map = MapRect();
        foreach (var place in _places)
        {
            if (click.Position.DistanceTo(At(map, place.Key)) <= SpotRadius(map) * 1.4f)
            {
                AcceptEvent();
                PlaceTapped?.Invoke(place);
                return;
            }
        }
    }

    public override void _Draw()
    {
        var map = MapRect();
        var picture = Art.Optional(Art.MapPath);
        if (picture is not null)
        {
            DrawTextureRect(picture, map, false);
        }
        else
        {
            DrawRect(map, new Color("C9945E"));
        }

        DrawPath(map);
        if (picture is null)
        {
            DrawStation(map.Position + Station * map.Size, SpotRadius(map));   // the map picture shows the station itself
        }
        foreach (var place in _places)
        {
            DrawPlace(map, place);
        }
    }

    private Rect2 MapRect()
    {
        var width = Mathf.Min(Size.X, Size.Y * MapAspect);
        var height = width / MapAspect;
        return new Rect2((Size.X - width) / 2, (Size.Y - height) / 2, width, height);
    }

    private static Vector2 At(Rect2 map, string placeKey) => map.Position + Spots[placeKey] * map.Size;

    private static float SpotRadius(Rect2 map) => map.Size.X * 0.085f;

    private void DrawPath(Rect2 map)
    {
        var from = map.Position + Station * map.Size;
        var width = map.Size.X * 0.018f;
        foreach (var place in _places)
        {
            var to = At(map, place.Key);
            if (place.Status == PlaceStatus.Rescued)
            {
                DrawLine(from, to, Palette.Outline, width * 1.6f);
                DrawLine(from, to, Palette.Spark, width);
            }
            else
            {
                DrawDashedLine(from, to, Palette.Outline with { A = 0.45f }, width * 0.6f, width * 2.2f);
            }
            from = to;
        }
    }

    private void DrawPlace(Rect2 map, PlaceState place)
    {
        var center = At(map, place.Key);
        var r = SpotRadius(map);
        var dim = place.Status == PlaceStatus.Later;

        if (place.CanStart)
        {
            var pulse = 1f + 0.12f * Mathf.Sin((float)_time * 4f);
            DrawCircle(center, r * 1.25f * pulse, Palette.Spark with { A = 0.6f });
        }

        var spot = new Rect2(center - new Vector2(r, r), new Vector2(r * 2, r * 2));
        var thumbnail = Art.Optional(Art.PlacePath(place.Key));
        if (thumbnail is not null)
        {
            DrawTextureRect(thumbnail, spot, false, dim ? new Color(0.5f, 0.5f, 0.55f) : Colors.White);
        }
        else
        {
            DrawRect(spot, dim ? Palette.BgDeep : Palette.BgBase);
        }
        DrawRect(spot, Palette.Outline, false, 4f);

        if (place.Status == PlaceStatus.Rescued)
        {
            DrawRescuedSign(center + new Vector2(r * 0.7f, -r * 0.7f), r * 0.45f);
        }
        else
        {
            RobotArt.Draw(this, center, r * 1.4f, place.RobotKey, tint: dim ? new Color(0.45f, 0.45f, 0.5f) : null);
        }

        if (place.Foggy)
        {
            DrawFog(center, r);
        }

        var font = ThemeDB.FallbackFont;
        var size = (int)(r * 0.42f);
        var name = Tr(Core.Localization.TranslationKeys.Place(place.Key));
        var textWidth = font.GetStringSize(name, HorizontalAlignment.Left, -1, size).X;
        var baseline = center + new Vector2(-textWidth / 2, r + size * 1.15f);
        DrawString(font, baseline + new Vector2(2, 2), name, HorizontalAlignment.Left, -1, size, Palette.Outline with { A = 0.6f });
        DrawString(font, baseline, name, HorizontalAlignment.Left, -1, size, dim ? Palette.BgBase.Darkened(0.2f) : Colors.White);
    }

    private void DrawFog(Vector2 center, float r)
    {
        var fog = new Color(0.92f, 0.94f, 0.97f, 0.55f);
        DrawCircle(center + new Vector2(-r * 0.55f, r * 0.15f), r * 0.65f, fog);
        DrawCircle(center + new Vector2(r * 0.5f, r * 0.2f), r * 0.6f, fog);
        DrawCircle(center + new Vector2(0, -r * 0.3f), r * 0.7f, fog);
    }

    private void DrawRescuedSign(Vector2 center, float r)
    {
        DrawCircle(center, r, Palette.RescueGreen);
        DrawArc(center, r, 0, Mathf.Tau, 24, Palette.Outline, 4f);
        DrawPolyline([center + new Vector2(-r * 0.5f, 0), center + new Vector2(-r * 0.1f, r * 0.4f), center + new Vector2(r * 0.55f, -r * 0.4f)], Colors.White, r * 0.22f);
    }

    private void DrawStation(Vector2 center, float r)
    {
        var body = new Rect2(center - new Vector2(r, r * 0.5f), new Vector2(r * 2, r));
        DrawRect(body, Palette.BgBase);
        DrawRect(body, Palette.Outline, false, 4f);
        DrawCircle(center - new Vector2(0, r * 0.6f), r * 0.4f, Palette.RobotBlue);
        DrawArc(center - new Vector2(0, r * 0.6f), r * 0.4f, 0, Mathf.Tau, 24, Palette.Outline, 4f);
    }
}
