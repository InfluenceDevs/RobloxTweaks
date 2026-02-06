using System.Windows.Controls;
using System.Diagnostics;
using System.Management;

namespace RobloxFPSOptimizer.Pages
{
    /// <summary>
    /// Interaction logic for OptimizationPage.xaml
    /// </summary>
    public partial class OptimizationPage : Page
    {
        public OptimizationPage()
        {
            InitializeComponent();
            OptimizeButton.Click += OptimizeButton_Click;
        }

        private void OptimizeButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            try
            {
                Logger.Log("Starting FPS optimization...");
                OptimizeStatus.Text = "Status: Optimizing...";

                if (CloseBackgroundCheck.IsChecked == true)
                {
                    CloseUnnecessaryProcesses();
                }

                if (DisableEffectsCheck.IsChecked == true)
                {
                    DisableVisualEffects();
                }

                Logger.Log("FPS optimization completed.");
                OptimizeStatus.Text = "Status: Optimization Complete";
            }
            catch (Exception ex)
            {
                Logger.LogError("Error during optimization", ex);
                OptimizeStatus.Text = "Status: Error occurred";
            }
        }

        private void CloseUnnecessaryProcesses()
        {
            // Simple example: close some common background apps
            string[] processesToClose = { "chrome", "firefox", "edge", "spotify", "discord" };
            foreach (string proc in processesToClose)
            {
                try
                {
                    Process[] processes = Process.GetProcessesByName(proc);
                    foreach (Process p in processes)
                    {
                        p.Kill();
                        Logger.Log($"Closed process: {proc}");
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError($"Failed to close {proc}", ex);
                }
            }
        }

        private void DisableVisualEffects()
        {
            // This would require Windows API calls to disable visual effects
            // For now, just log
            Logger.Log("Visual effects disabled (placeholder)");
        }
    }
}