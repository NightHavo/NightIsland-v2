using System.IO;
using Windows.Media.Control;
using Windows.Storage.Streams;

namespace NightIsland.Services;

public sealed record MediaSnapshot(
    string Title,
    string Artist,
    string Album,
    string Status,
    bool IsPlaying,
    byte[]? Artwork,
    TimeSpan Position,
    TimeSpan Duration,
    bool HasSession);

/// <summary>Reads and controls the active Windows media session.</summary>
public sealed class MediaSessionService
{
    private GlobalSystemMediaTransportControlsSessionManager? _manager;

    public async Task<MediaSnapshot> ReadAsync()
    {
        _manager ??= await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
        var session = _manager.GetCurrentSession();
        if (session is null)
            return Empty("Ожидание воспроизведения");

        var properties = await session.TryGetMediaPropertiesAsync();
        var playback = session.GetPlaybackInfo();
        bool playing = playback?.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
        string status = playing ? "СЕЙЧАС ИГРАЕТ" : "ВОСПРОИЗВЕДЕНИЕ НА ПАУЗЕ";

        byte[]? artwork = null;
        if (properties.Thumbnail is not null)
        {
            try
            {
                using IRandomAccessStreamWithContentType stream = await properties.Thumbnail.OpenReadAsync();
                if (stream.Size > 0 && stream.Size <= 5 * 1024 * 1024)
                {
                    using var reader = new DataReader(stream.GetInputStreamAt(0));
                    await reader.LoadAsync((uint)stream.Size);
                    artwork = new byte[(int)stream.Size];
                    reader.ReadBytes(artwork);
                }
            }
            catch { artwork = null; }
        }

        var timeline = session.GetTimelineProperties();
        TimeSpan position = timeline.Position < TimeSpan.Zero ? TimeSpan.Zero : timeline.Position;
        TimeSpan duration = timeline.EndTime > TimeSpan.Zero ? timeline.EndTime : TimeSpan.Zero;

        return new MediaSnapshot(
            string.IsNullOrWhiteSpace(properties.Title) ? "Без названия" : properties.Title,
            string.IsNullOrWhiteSpace(properties.Artist) ? "Неизвестный исполнитель" : properties.Artist,
            properties.AlbumTitle ?? string.Empty,
            status,
            playing,
            artwork,
            position,
            duration,
            true);
    }

    public async Task TogglePlaybackAsync()
    {
        _manager ??= await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
        var session = _manager.GetCurrentSession();
        if (session is null) return;
        var playback = session.GetPlaybackInfo();
        if (playback?.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing)
            await session.TryPauseAsync();
        else
            await session.TryPlayAsync();
    }

    public async Task NextAsync()
    {
        _manager ??= await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
        var session = _manager.GetCurrentSession();
        if (session is not null) await session.TrySkipNextAsync();
    }

    public async Task PreviousAsync()
    {
        _manager ??= await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
        var session = _manager.GetCurrentSession();
        if (session is not null) await session.TrySkipPreviousAsync();
    }

    private static MediaSnapshot Empty(string status) => new(
        "Пока ничего не играет", "Запусти музыку в поддерживаемом приложении Windows", string.Empty,
        status, false, null, TimeSpan.Zero, TimeSpan.Zero, false);
}
