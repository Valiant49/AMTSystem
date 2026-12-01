using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

using AMTSystem.Core.Models;
using AMTSystem.Data.Repositories;

namespace AMTSystem.Wpf.Views.PersonnelMgmt;

public partial class AllPersonnel : UserControl
{
    private List<Personnel> _allPersonnel = new();
    private bool _isLoading = false;

    public AllPersonnel()
    {
        InitializeComponent();
        Loaded += AllPersonnel_Loaded;
    }

    // ==========================================
    // PAGE LOADING
    // ==========================================

    private void AllPersonnel_Loaded(object sender, RoutedEventArgs e)
    {
        _isLoading = true;

        LoadFilters();
        LoadPersonnel();

        _isLoading = false;

        ApplyFilters();
    }

    private void LoadFilters()
    {
        try
        {
            // Add an "All" choice at the top of each dropdown
            var departments = PersonnelRepository.GetDepartments();
            departments.Insert(0, new Department { Id = 0, DepartmentName = "All Departments" });
            DepartmentFilterCombo.ItemsSource = departments;
            DepartmentFilterCombo.SelectedIndex = 0;

            var statuses = PersonnelRepository.GetAccountStatuses();
            statuses.Insert(0, new AccountStatus { Id = 0, Name = "All Statuses" });
            StatusFilterCombo.ItemsSource = statuses;
            StatusFilterCombo.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not load the filter options: " + ex.Message,
                "Database Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void LoadPersonnel()
    {
        try
        {
            _allPersonnel = PersonnelRepository.GetPersonnels();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not load personnel: " + ex.Message,
                "Database Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            _allPersonnel = new List<Personnel>();
        }
    }

    // ==========================================
    // SEARCH AND FILTERS
    // ==========================================

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        if (_isLoading)
            return;

        string searchText = SearchBox.Text.Trim();

        int departmentId = DepartmentFilterCombo.SelectedValue as int? ?? 0;
        int statusId = StatusFilterCombo.SelectedValue as int? ?? 0;

        PersonnelGrid.ItemsSource = _allPersonnel
            .Where(p =>
                // search: name or employee number
                (string.IsNullOrWhiteSpace(searchText) ||
                    Contains(p.FullName, searchText) ||
                    Contains(p.EmployeeNo, searchText)) &&
                // department: 0 means "All"
                (departmentId == 0 || p.DepartmentId == departmentId) &&
                // status: 0 means "All"
                (statusId == 0 || p.StatusId == statusId))
            .ToList();
    }

    private static bool Contains(string? source, string searchText)
    {
        return source?.Contains(
            searchText,
            StringComparison.OrdinalIgnoreCase) ?? false;
    }

    // ==========================================
    // RESET
    // ==========================================

    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        _isLoading = true;

        SearchBox.Clear();
        DepartmentFilterCombo.SelectedIndex = 0;
        StatusFilterCombo.SelectedIndex = 0;

        _isLoading = false;

        ApplyFilters();
    }
}