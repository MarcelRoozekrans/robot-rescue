namespace RobotRescue.Core.Station;

/// <summary>
/// The rescue station of Home Rock: five rooms in a fixed order. Each newly rescued robot opens the
/// next closed room and lives in it. There is no currency and no cost. Plain state, no Godot.
/// </summary>
public sealed class HomeStation
{
    private readonly List<string> _rescued = [];
    private bool _celebrationShown;
    private bool _openingSeen;
    private bool _soundOn = true;

    public HomeStation()
    {
        RescuedRobots = _rescued.AsReadOnly();
    }

    /// <summary>The robots in the order they were rescued. The first one lives in the first room.</summary>
    public IReadOnlyList<string> RescuedRobots { get; }

    /// <summary>True once the celebration for the fifth robot has been shown.</summary>
    public bool CelebrationShown => _celebrationShown;

    /// <summary>True once the opening pictures of the story have been seen or skipped.</summary>
    public bool OpeningSeen => _openingSeen;

    /// <summary>True when the game plays its sounds. On for a new game; the player can switch it off on the station.</summary>
    public bool SoundOn => _soundOn;

    /// <summary>True when all five robots are rescued and the celebration has not been shown yet.</summary>
    public bool CelebrationPending => IsComplete && !_celebrationShown;

    public int OpenRoomCount => _rescued.Count;

    /// <summary>True when all five rooms are open.</summary>
    public bool IsComplete => _rescued.Count == StationRooms.Order.Count;

    /// <summary>The five rooms in order, open or closed.</summary>
    public IReadOnlyList<StationRoom> Rooms =>
        [.. StationRooms.Order.Select((key, i) => i < _rescued.Count
            ? new StationRoom(key, true, _rescued[i])
            : new StationRoom(key, false, null))];

    /// <summary>Rebuilds a station from the robots rescued so far, in rescue order.</summary>
    /// <exception cref="ArgumentException">A key is blank, a robot appears twice or there are more than five.</exception>
    public static HomeStation Restore(
        IEnumerable<string> rescuedRobots, bool celebrationShown = false, bool openingSeen = false, bool soundOn = true)
    {
        var station = new HomeStation();
        foreach (var robot in rescuedRobots)
        {
            if (string.IsNullOrWhiteSpace(robot))
            {
                throw new ArgumentException("A robot needs a key.", nameof(rescuedRobots));
            }
            if (station._rescued.Contains(robot))
            {
                throw new ArgumentException($"Robot {robot} appears twice.", nameof(rescuedRobots));
            }
            if (station.IsComplete)
            {
                throw new ArgumentException("The station has only five rooms.", nameof(rescuedRobots));
            }
            station._rescued.Add(robot);
        }
        station._celebrationShown = celebrationShown && station.IsComplete;
        station._openingSeen = openingSeen;
        station._soundOn = soundOn;
        return station;
    }

    /// <summary>The celebration was shown. Does nothing before the station is complete.</summary>
    public void MarkCelebrated()
    {
        if (IsComplete)
        {
            _celebrationShown = true;
        }
    }

    /// <summary>The opening was seen or skipped, so it does not show again on start.</summary>
    public void MarkOpeningSeen() => _openingSeen = true;

    /// <summary>Switches the game's sounds on or off.</summary>
    public void SetSound(bool on) => _soundOn = on;

    /// <summary>A robot was rescued: it opens the next closed room and lives there.</summary>
    public RescueResult Rescue(string robotKey)
    {
        if (string.IsNullOrWhiteSpace(robotKey))
        {
            throw new ArgumentException("A robot needs a key.", nameof(robotKey));
        }
        if (_rescued.Contains(robotKey))
        {
            return new RescueResult(RescueOutcome.AlreadyRescued, null, false);
        }
        if (IsComplete)
        {
            return new RescueResult(RescueOutcome.StationFull, null, false);
        }

        _rescued.Add(robotKey);
        return new RescueResult(RescueOutcome.RoomOpened, StationRooms.Order[_rescued.Count - 1], IsComplete);
    }
}
