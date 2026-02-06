using System.Diagnostics;
using System.Windows.Controls;

namespace RobloxNetworkOptimizer.Pages
{
    /// <summary>
    /// Interaction logic for AboutPage.xaml
    /// </summary>
    public partial class AboutPage : Page
    {
        public AboutPage()
        {
            InitializeComponent();
        }

        private void DiscordButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://discord.gg/resurrect",
                    UseShellExecute = true
                });
                Logger.Log("Opened Discord link.");
            }
            catch (Exception ex)
            {
                Logger.LogError("Failed to open Discord link", ex);
            }
        }
    }
}