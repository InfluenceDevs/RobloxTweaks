using System.Windows.Controls;
using System.Diagnostics;
using System.Management;
using System.Windows.Threading;
using System.Collections.ObjectModel;
using System.Linq;

namespace RobloxFPSOptimizer.Pages
{
    /// <summary>
    /// Interaction logic for MonitorPage.xaml
    /// </summary>
    public partial class MonitorPage : Page
    {
        private PerformanceCounter cpuCounter;
        private PerformanceCounter ramCounter;
        private DispatcherTimer timer;
        private ObservableCollection<string> processes;

        public MonitorPage()
        {
            InitializeComponent();
            InitializeCounters();
            processes = new ObservableCollection<string>();
            ProcessList.ItemsSource = processes;
            StartMonitoring();
        }

        private void InitializeCounters()
        {
            try
            {
                cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                ramCounter = new PerformanceCounter("Memory", "% Committed Bytes In Use");
                Logger.Log("Performance counters initialized.");
            }
            catch (Exception ex)
            {
                Logger.LogError("Failed to initialize performance counters", ex);
            }
        }

        private void StartMonitoring()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
            Logger.Log("Monitoring started.");
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            try
            {
                bool isRobloxRunning = Process.GetProcessesByName("RobloxPlayer").Length > 0;

                if (isRobloxRunning)
                {
                    StatsPanel.Visibility = System.Windows.Visibility.Visible;
                    NoRobloxText.Visibility = System.Windows.Visibility.Collapsed;

                    if (cpuCounter != null)
                    {
                        CpuText.Text = $"{cpuCounter.NextValue():F1}%";
                    }
                    if (ramCounter != null)
                    {
                        RamText.Text = $"{ramCounter.NextValue():F1}%";
                    }
                    // GPU monitoring would require additional setup
                    GpuText.Text = "N/A";

                    LoadProcesses();
                }
                else
                {
                    StatsPanel.Visibility = System.Windows.Visibility.Collapsed;
                    NoRobloxText.Visibility = System.Windows.Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error updating monitor", ex);
            }
        }

        private void LoadProcesses()
        {
            try
            {
                processes.Clear();
                Process[] procList = Process.GetProcesses();
                foreach (Process p in procList.OrderByDescending(p => p.WorkingSet64))
                {
                    processes.Add($"{p.ProcessName} - {p.WorkingSet64 / 1024 / 1024} MB");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Error loading processes", ex);
            }
        }
    }
}