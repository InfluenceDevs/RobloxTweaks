using System.Windows.Controls;
using System.Windows.Threading;
using System.Diagnostics;

namespace RobloxNetworkOptimizer.Pages
{
    /// <summary>
    /// Interaction logic for OverviewPage.xaml
    /// </summary>
    public partial class OverviewPage : Page
    {
        private DispatcherTimer timer;

        public OverviewPage()
        {
            InitializeComponent();
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            bool isRobloxRunning = Process.GetProcessesByName("RobloxPlayer").Length > 0;

            if (isRobloxRunning)
            {
                StatsPanel.Visibility = System.Windows.Visibility.Visible;
                NoRobloxText.Visibility = System.Windows.Visibility.Collapsed;

                // Update stats from main window or something
                // For now, placeholder
                PingText.Text = "25";
                JitterText.Text = "2 ms";
                PacketLossText.Text = "0.1%";
                ReplicationDelayText.Text = "50 ms";
                ServerRegionText.Text = "US East";
                ConnectionTypeText.Text = "WiFi";
            }
            else
            {
                StatsPanel.Visibility = System.Windows.Visibility.Collapsed;
                NoRobloxText.Visibility = System.Windows.Visibility.Visible;
            }
        }
    }
}