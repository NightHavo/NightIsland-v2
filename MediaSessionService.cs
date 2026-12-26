using Windows.Media.Control;
using Windows.Storage.Streams;

namespace NightIsland.Services;

public sealed record MediaSnapshot(
    string Title,
    string Artist,
    string Album,
    string Status,
    bool IsPlaying,
    bool CanSeek,
    byte[]? Artwork,
    TimeSpan Position,
    TimeSpan Duration,
    DateTimeOffset TimelineUpdatedAt,
    bool HasSession);

/// <summary>Reads and controls the active Windows Global System Media Transport Controls session.</summary>
public sealed class MediaSessionService
{
    private GlobalSystemMediaTransportControlsSessionManager? _manager;
    private string _artworkKey = string.Empty;
    private byte[]? _cachedArtwork;

    private async Task<GlobalSystemMediaTransportControlsSession?> GetSessionAsync()
    {
        _manager ??= await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
        return _manager.GetCurrentSession();
    }

    public async Task<MediaSnapshot> ReadAsync()
    {
        var session = await GetSessionAsync();
        if (session is null) return Empty("ОЖИДАНИЕ ВОСПРОИЗВЕДЕНИЯ");

        var properties = await session.TryGetMediaPropertiesAsync();
        var playback = session.GetPlaybackInfo();
        var timeline = session.GetTimelineProperties();
        bool playing = playback?.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
        bool canSeek = playback?.Controls?.IsPlaybackPositionEnabled == true;

        string title = string.IsNullOrWhiteSpace(properties.Title) ? "Без названия" : properties.Title;
        string artist = string.IsNullOrWhiteSpace(properties.Artist) ? "Неизвестный исполнитель" : properties.Artist;
        string album = properties.AlbumTitle ?? string.Empty;
        string artworkKey = $"{title}\u001f{artist}\u001f{album}";

        if (_artworkKey != artworkKey)
        {
            _artworkKey = artworkKey;
            _cachedArtwork = await ReadArtworkAsync(properties.Thumbnail);
        }

        TimeSpan duration = timeline.EndTime > timeline.StartTime
            ? timeline.EndTime - timeline.StartTime
            : TimeSpan.Zero;
        TimeSpan position = timeline.Position - timeline.StartTime;
        if (position < TimeSpan.Zero) position = TimeSpan.Zero;
        if (duration > TimeSpan.Zero && position > duration) position = duration;

        return new MediaSnapshot(
            title, artist, album,
            playing ? "СЕЙЧАС ИГРАЕТ" : "НА ПАУЗЕ",
            playing, canSeek, _cachedArtwork,
            position, duration, timeline.LastUpdatedTime, true);
    }

    public async Task<bool> SeekAsync(TimeSpan position)
    {
        var session = await GetSessionAsync();
        if (session is null) return false;
        var playback = session.GetPlaybackInfo();
        if (playback?.Controls?.IsPlaybackPositionEnabled != true) return false;
        var timeline = session.GetTimelineProperties();
        TimeSpan duration = timeline.EndTime - timeline.StartTime;
        if (duration <= TimeSpan.Zero) return false;
        TimeSpan target = position < TimeSpan.Zero ? TimeSpan.Zero : position > duration ? duration : position;
        return await session.TryChangePlaybackPositionAsync((timeline.StartTime + target).Ticks);
    }

    public async Task TogglePlaybackAsync()
    {
        var session = await GetSessionAsync();
        if (session is null) return;
        if (session.GetPlaybackInfo()?.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing)
            await session.TryPauseAsync();
        else
            await session.TryPlayAsync();
    }

    public async Task NextAsync()
    {
        var session = await GetSessionAsync();
        if (session is not null) await session.TrySkipNextAsync();
    }

    public async Task PreviousAsync()
    {
        var session = await GetSessionAsync();
        if (session is not null) await session.TrySkipPreviousAsync();
    }

    private static async Task<byte[]?> ReadArtworkAsync(IRandomAccessStreamReference? thumbnail)
    {
        if (thumbnail is null) return null;
        try
        {
            using IRandomAccessStreamWithContentType stream = await thumbnail.OpenReadAsync();
            if (stream.Size <= 0 || stream.Size > 5 * 1024 * 1024) return null;
            using var reader = new DataReader(stream.GetInputStreamAt(0));
            await reader.LoadAsync((uint)stream.Size);
            var bytes = new byte[(int)stream.Size];
            reader.ReadBytes(bytes);
            return bytes;
        }
        catch { return null; }
    }

    private static MediaSnapshot Empty(string status) => new(
        "Пока ничего не играет", "Запусти музыку в приложении с поддержкой Windows Media Session", string.Empty,
        status, false, false, null, TimeSpan.Zero, TimeSpan.Zero, DateTimeOffset.UtcNow, false);
}
