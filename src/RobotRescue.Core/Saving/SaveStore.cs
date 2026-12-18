using RobotRescue.Core.Station;

namespace RobotRescue.Core.Saving;

/// <summary>Loads and saves the station. Loading never throws: anything unusable becomes a new game.</summary>
public sealed class SaveStore(ISaveStorage storage)
{
    public LoadResult Load()
    {
        string? text;
        try
        {
            text = storage.Read();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return new LoadResult(new HomeStation(), LoadStatus.Broken);
        }

        var result = SaveSerializer.Deserialize(text);
        if (result.Status is LoadStatus.Broken or LoadStatus.UnsupportedVersion)
        {
            try
            {
                storage.SetAsideUnusable();
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // The unusable save stays where it is; the next save replaces it.
            }
        }
        return result;
    }

    public void Save(HomeStation station) => storage.Write(SaveSerializer.Serialize(station));
}
