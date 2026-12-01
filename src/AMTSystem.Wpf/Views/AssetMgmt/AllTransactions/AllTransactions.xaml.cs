using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

using AmtSystem.Core.Models;
using AMTSystem.Data.Repositories;

using MySqlConnector;

namespace AMTSystem.Wpf.Views.AssetMgmt.AllTransactions;
/// <summary>
/// Interaction logic for AllTransactions.xaml
/// </summary>
public partial class AllTransactions : UserControl
{
    private readonly AssetTransactionRepository _txRepo = new();
    
    public AllTransactions()
    {
        InitializeComponent();
        Loaded += async (s, e) => await LoadAsync();
    }

    private CollectionViewSource TxSource => (CollectionViewSource)Resources["TxView"];

    private async Task LoadAsync()
    {
        try
        {
            var records = await _txRepo.GetAllTransactionRecordsAsync();

            foreach (var g in records.GroupBy(r => r.BatchId))
            {
                int total = g.Count();
                int returned = g.Count(r => r.ReturnedAt != null);
                string status = returned == total ? "Returned"
                                : returned == 0 ? "Outstanding"
                                                  : "Partially returned";

                foreach (var r in g)
                {
                    r.BatchItemCount = total;
                    r.BatchReturnedCount = returned;
                    r.BatchStatus = status;
                }

                TxSource.Source = records;
                RefreshView();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not load transactions: " + ex.Message);
        }
    }

    private void TxView_Filter(object sender, FilterEventArgs e)
    {
        if (e.Item is not TransactionRecord r) { e.Accepted = false; return; }
        if (StatusCombo == null) { e.Accepted = true; return; }   // still initializing

        string status = (StatusCombo.SelectedItem as ComboBoxItem)?.Content as string ?? "All";
        if (status != "All" && r.BatchStatus != status) { e.Accepted = false; return; }

        string type = (TypeCombo.SelectedItem as ComboBoxItem)?.Content as string ?? "All";
        if (type != "All" && r.TransactionType != type) { e.Accepted = false; return; }

        if (FromPicker.SelectedDate is DateTime from && r.BatchDate.Date < from.Date)
        { e.Accepted = false; return; }

        if (ToPicker.SelectedDate is DateTime to && r.BatchDate.Date > to.Date)
        { e.Accepted = false; return; }

        string text = SearchBox.Text?.Trim() ?? "";
        if (text.Length > 0)
        {
            bool match =
                Has(r.Tag, text) || Has(r.SerialNumber, text) ||
                Has(r.PersonnelName, text) || Has(r.EmployeeNo, text) ||
                r.BatchId.ToString() == text.TrimStart('#');
            e.Accepted = match;
            return;
        }

        e.Accepted = true;
    }

    private static bool Has(string? value, string text)
        => value?.Contains(text, StringComparison.OrdinalIgnoreCase) ?? false;

    private void RefreshView()
    {
        var view = TxSource.View;
        if (view == null) return;

        view.Refresh();

        var shown = view.Cast<TransactionRecord>().ToList();
        int batches = shown.Select(r => r.BatchId).Distinct().Count();

        SummaryText.Text = $"Showing {batches} batches, {shown.Count} items";
        EmptyStateText.Visibility = shown.Count == 0 ? Visibility.Visible : Visibility.Hidden;
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (IsLoaded) RefreshView();
    }

    private void Filter_Changed(object sender, EventArgs e)
    {
        if (IsLoaded) RefreshView();
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Clear();
        StatusCombo.SelectedIndex = 1;   // Outstanding
        TypeCombo.SelectedIndex = 0;
        FromPicker.SelectedDate = null;
        ToPicker.SelectedDate = null;
        RefreshView();
    }

    private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        => await LoadAsync();

}
