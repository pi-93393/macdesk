using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Windows.Media.Control;
using Windows.Storage.Streams;

namespace MacDesk.Services
{
    public sealed class MediaService
    {
        private readonly Dispatcher _dispatcher = Dispatcher.CurrentDispatcher;

        private GlobalSystemMediaTransportControlsSessionManager? _manager;
        private GlobalSystemMediaTransportControlsSession? _session;

        public string Title { get; private set; } = "";
        public string Artist { get; private set; } = "";
        public bool IsPlaying { get; private set; }
        public bool HasSession { get; private set; }
        public ImageSource? Thumbnail { get; private set; }

        public event Action? Updated;

        public async Task StartAsync()
        {
            try
            {
                _manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
                _manager.SessionsChanged += OnSessionsChanged;
                _manager.CurrentSessionChanged += OnCurrentSessionChanged;
                RefreshSession();
            }
            catch
            {
            }
        }

        public async Task TogglePlayPauseAsync()
        {
            try
            {
                if (_session != null)
                {
                    await _session.TryTogglePlayPauseAsync();
                }
            }
            catch
            {
            }
        }

        public async Task SkipNextAsync()
        {
            try
            {
                if (_session != null)
                {
                    await _session.TrySkipNextAsync();
                }
            }
            catch
            {
            }
        }

        public async Task SkipPreviousAsync()
        {
            try
            {
                if (_session != null)
                {
                    await _session.TrySkipPreviousAsync();
                }
            }
            catch
            {
            }
        }

        private void OnSessionsChanged(GlobalSystemMediaTransportControlsSessionManager sender, SessionsChangedEventArgs args)
        {
            RefreshSession();
        }

        private void OnCurrentSessionChanged(GlobalSystemMediaTransportControlsSessionManager sender, CurrentSessionChangedEventArgs args)
        {
            RefreshSession();
        }

        private void RefreshSession()
        {
            try
            {
                var session = _manager?.GetCurrentSession();
                if (session == _session)
                {
                    return;
                }

                if (_session != null)
                {
                    _session.MediaPropertiesChanged -= OnSessionUpdated;
                    _session.PlaybackInfoChanged -= OnSessionUpdated;
                }

                _session = session;

                if (_session != null)
                {
                    _session.MediaPropertiesChanged += OnSessionUpdated;
                    _session.PlaybackInfoChanged += OnSessionUpdated;
                }

                _ = UpdateMediaAsync();
            }
            catch
            {
                SetNoSession();
            }
        }

        private void OnSessionUpdated(GlobalSystemMediaTransportControlsSession sender, object args)
        {
            _ = UpdateMediaAsync();
        }

        private async Task UpdateMediaAsync()
        {
            try
            {
                var session = _session;
                if (session == null)
                {
                    SetNoSession();
                    return;
                }

                var properties = await session.TryGetMediaPropertiesAsync();
                var playback = session.GetPlaybackInfo();
                bool playing = playback?.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;

                ImageSource? thumbnail = null;
                if (properties.Thumbnail != null)
                {
                    thumbnail = await LoadThumbnailAsync(properties.Thumbnail);
                }

                _dispatcher.Invoke(() =>
                {
                    Title = properties.Title ?? "";
                    Artist = properties.Artist ?? "";
                    IsPlaying = playing;
                    Thumbnail = thumbnail;
                    HasSession = !string.IsNullOrEmpty(Title) || !string.IsNullOrEmpty(Artist);
                    Updated?.Invoke();
                });
            }
            catch
            {
                _dispatcher.Invoke(() =>
                {
                    SetNoSession();
                    Updated?.Invoke();
                });
            }
        }

        private void SetNoSession()
        {
            Title = "";
            Artist = "";
            IsPlaying = false;
            HasSession = false;
            Thumbnail = null;
            Updated?.Invoke();
        }

        private static async Task<ImageSource?> LoadThumbnailAsync(IRandomAccessStreamReference reference)
        {
            try
            {
                using var stream = await reference.OpenReadAsync();
                using var memory = new MemoryStream();
                await stream.AsStreamForRead().CopyToAsync(memory);
                memory.Position = 0;

                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.DecodePixelWidth = 96;
                image.StreamSource = memory;
                image.EndInit();
                image.Freeze();
                return image;
            }
            catch
            {
                return null;
            }
        }
    }
}
