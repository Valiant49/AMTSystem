using System.Windows.Controls;

namespace AMTSystem.Wpf.Views.AssetMgmt.Tracking;
/// <summary>
/// Interaction logic for TrackAssets.xaml
/// </summary>
public partial class TrackAssets : UserControl
{
    public TrackAssets()
    {
        InitializeComponent();
        DataContext = TrackingModule.Instance.ViewModel;
    }
}
