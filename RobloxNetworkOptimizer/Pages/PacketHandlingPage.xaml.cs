using System.Windows.Controls;

namespace RobloxNetworkOptimizer.Pages
{
    /// <summary>
    /// Interaction logic for PacketHandlingPage.xaml
    /// </summary>
    public partial class PacketHandlingPage : Page
    {
        public PacketHandlingPage()
        {
            InitializeComponent();
            CappedSendRadio.Checked += (s, e) => SendRateSlider.IsEnabled = true;
            AutoSendRadio.Checked += (s, e) => SendRateSlider.IsEnabled = false;
        }
    }
}