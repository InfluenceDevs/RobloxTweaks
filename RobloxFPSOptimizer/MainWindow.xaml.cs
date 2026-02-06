using System.Diagnostics;
using System.Management;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace RobloxFPSOptimizer;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private PerformanceCounter cpuCounter;
    private PerformanceCounter ramCounter;
    private DispatcherTimer timer;

    public MainWindow()
    {
        try
        {
            InitializeComponent();
            SidebarListBox.SelectionChanged += SidebarListBox_SelectionChanged;
            NavigateToPage("Performance Monitor");
            Logger.Log("FPS Optimizer started");

            // Initialize performance counters
            cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            ramCounter = new PerformanceCounter("Memory", "% Committed Bytes In Use");

            // Setup timer for monitoring
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();

            // Initial update
            UpdatePerformanceMetrics();
            LoadProcesses();
        }
        catch (Exception ex)
        {
            Logger.LogError("Error initializing FPS Optimizer", ex);
            MessageBox.Show($"Error initializing: {ex.Message}");
        }
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        UpdatePerformanceMetrics();
        LoadProcesses();
    }

    private void UpdatePerformanceMetrics()
    {
        try
        {
            float cpuUsage = cpuCounter.NextValue();
            float ramUsage = ramCounter.NextValue();

            if (ContentFrame.Content is Pages.MonitorPage page)
            {
                page.CpuText.Text = $"{cpuUsage:F1}%";
                page.RamText.Text = $"{ramUsage:F1}%";
                page.GpuText.Text = "N/A"; // Placeholder
            }
        }
        catch (Exception ex)
        {
            Logger.LogError("Error updating performance metrics", ex);
        }
    }

    private void LoadProcesses()
    {
        try
        {
            if (ContentFrame.Content is Pages.MonitorPage page)
            {
                page.ProcessList.Items.Clear();
                var processes = Process.GetProcesses()
                    .Where(p => !string.IsNullOrEmpty(p.MainWindowTitle))
                    .OrderByDescending(p => p.WorkingSet64)
                    .Take(20);

                foreach (var process in processes)
                {
                    page.ProcessList.Items.Add($"{process.ProcessName} - {process.WorkingSet64 / 1024 / 1024} MB");
                }
            }
        }
        catch (Exception ex)
        {
            Logger.LogError("Error loading processes", ex);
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
            "Performance Monitor" => new Pages.MonitorPage(),
            "Optimization" => new Pages.OptimizationPage(),
            "Settings" => new Pages.SettingsPage(),
            "About" => new Pages.AboutPage(),
            _ => new Pages.MonitorPage()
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