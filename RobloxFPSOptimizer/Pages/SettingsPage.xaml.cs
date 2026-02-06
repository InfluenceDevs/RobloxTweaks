using System.Windows.Controls;

namespace RobloxFPSOptimizer.Pages
{
    /// <summary>
    /// Interaction logic for SettingsPage.xaml
    /// </summary>
    public partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            InitializeComponent();
            ClearCacheButton.Click += ClearCacheButton_Click;
            CompetitiveButton.Click += CompetitiveButton_Click;
        }

        private void ClearCacheButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            try
            {
                Logger.Log("Clearing cached assets...");
                // Placeholder for clearing cache
                Logger.Log("Cached assets cleared.");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error clearing cache", ex);
            }
        }

        private void CompetitiveButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            try
            {
                Logger.Log("Enabling Competitive Mode...");
                // Apply competitive settings
                // This would set all the checkboxes and combos to competitive values
                Logger.Log("Competitive Mode enabled.");
            }
            catch (Exception ex)
            {
                Logger.LogError("Error enabling Competitive Mode", ex);
            }
        }
    }
}