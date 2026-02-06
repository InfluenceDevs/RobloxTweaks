using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Windows.Threading;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace RobloxNetworkOptimizer;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private DispatcherTimer? _timer;
    private ObservableCollection<long> _pingValues = new ObservableCollection<long>();
    private int _maxHistory = 60; // 1 minute at 1s intervals
    private Ping _ping = new Ping();
    private string _targetHost = "roblox.com";

    public MainWindow()
    {
        try
        {
            InitializeComponent();
            SidebarListBox.SelectionChanged += SidebarListBox_SelectionChanged;
            // Set initial page
            NavigateToPage("Overview / Status");
            Logger.Log("Application started");

            // Start monitoring
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += async (s, e) => await UpdateNetworkMetrics();
            _timer.Start();
        }
        catch (Exception ex)
        {
            Logger.LogError("Error initializing", ex);
            System.Windows.MessageBox.Show($"Error initializing: {ex.Message}", "Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private async Task UpdateNetworkMetrics()
    {
        try
        {
            var reply = await _ping.SendPingAsync(_targetHost, 1000);
            if (reply.Status == IPStatus.Success)
            {
                long ping = reply.RoundtripTime;
                _pingValues.Add(ping);
                if (_pingValues.Count > _maxHistory) _pingValues.RemoveAt(0);

                // Update UI on monitoring page if active
                if (ContentFrame.Content is Pages.MonitoringPage page)
                {
                    page.PingText.Text = $"{ping} ms";
                    page.JitterText.Text = "0 ms"; // Placeholder
                    page.PacketLossText.Text = "0%";
                    page.LatencyText.Text = $"{ping} ms";
                }
            }
            else
            {
                // Handle failure
                if (ContentFrame.Content is Pages.MonitoringPage page)
                {
                    page.PingText.Text = "Timeout";
                    page.LatencyText.Text = "Timeout";
                    page.PacketLossText.Text = "100%";
                }
            }
        }
        catch (Exception ex)
        {
            Logger.LogError("Error updating metrics", ex);
        }
    }

    private void SidebarListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (SidebarListBox.SelectedItem is ListBoxItem item)
        {
            NavigateToPage(item.Content.ToString());
        }
    }

    private void NavigateToPage(string tag)
    {
        Page page = tag switch
        {
            "Overview / Status" => new Pages.OverviewPage(),
            "Packet Handling" => new Pages.PacketHandlingPage(),
            "Replication Control" => new Pages.ReplicationControlPage(),
            "Prediction & Smoothing" => new Pages.PredictionSmoothingPage(),
            "Lag Spike Protection" => new Pages.LagSpikeProtectionPage(),
            "Advanced / Unsafe" => new Pages.AdvancedUnsafePage(),
            "About" => new Pages.AboutPage(),
            _ => new Pages.OverviewPage()
        };
        ContentFrame.Navigate(page);

        // Add fade-in animation
        if (page != null)
        {
            page.Opacity = 0;
            DoubleAnimation fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300));
            page.BeginAnimation(UIElement.OpacityProperty, fadeIn);
        }
    }

    // Other methods can be added here
}