using System;
using System.Linq;
using System.Net.NetworkInformation;
using System.Windows.Threading;
using Windows.Networking.Connectivity;

namespace MacDesk.Services
{
    public sealed class NetworkStatusService
    {
        public bool IsConnected { get; private set; }
        public bool IsWifi { get; private set; }
        public string Ssid { get; private set; } = "";
        public uint? SignalBars { get; private set; }

        public event Action? Updated;

        private readonly DispatcherTimer _timer;

        public NetworkStatusService()
        {
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            _timer.Tick += (_, _) => Refresh();
            _timer.Start();
            Refresh();
        }

        public void Refresh()
        {
            try
            {
                var profile = NetworkInformation.GetInternetConnectionProfile();
                IsConnected = profile != null;
                SignalBars = profile?.GetSignalBars();
                Ssid = profile?.ProfileName ?? "";

                IsWifi = profile != null && NetworkInterface.GetAllNetworkInterfaces().Any(network =>
                    network.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 &&
                    network.OperationalStatus == OperationalStatus.Up);
            }
            catch
            {
                IsConnected = false;
                IsWifi = false;
                Ssid = "";
                SignalBars = null;
            }

            Updated?.Invoke();
        }
    }
}
