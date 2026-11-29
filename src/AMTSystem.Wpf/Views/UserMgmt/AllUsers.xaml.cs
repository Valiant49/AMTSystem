using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

using AMTSystem.Core.Models;
using AMTSystem.Data.Repositories;

namespace AMTSystem.Wpf.Views.UserMgmt;

public partial class AllUsers : UserControl
{
    private List<User> _allUsers = new();
    private bool _isLoading = false;

    public AllUsers()
    {
        InitializeComponent();
        Loaded += AllUsers_Loaded;
    }

    // ==========================================
    // PAGE LOADING
    // ==========================================

    private void AllUsers_Loaded(object sender, RoutedEventArgs e)
    {
        _isLoading = true;

        LoadFilters();
        LoadUsers();

        _isLoading = false;

        ApplyFilters();
    }

    private void LoadFilters()
    {
        try
        {
            // Add an "All" choice at the top of each dropdown
            var roles = UserRepository.GetRoles();
            roles.Insert(0, new User { Id = 0, Role = "All Roles" });
            RoleFilterCombo.ItemsSource = roles;
            RoleFilterCombo.SelectedIndex = 0;

            var statuses = UserRepository.GetStatuses();
            statuses.Insert(0, new User { Id = 0, Status = "All Statuses" });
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

    private void LoadUsers()
    {
        try
        {
            _allUsers = UserRepository.GetUsers();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not load users: " + ex.Message,
                "Database Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            _allUsers = new List<User>();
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

        string nameText = NameSearchBox.Text.Trim();
        string usernameText = UsernameSearchBox.Text.Trim();

        bool filterRole = RoleFilterCombo.SelectedIndex > 0;
        string roleName = (RoleFilterCombo.SelectedItem as User)?.Role ?? "";
        int statusId = StatusFilterCombo.SelectedValue as int? ?? 0;

        UserGrid.ItemsSource = _allUsers
            .Where(u =>
                // name search
                (string.IsNullOrWhiteSpace(nameText) ||
                    Contains(u.FullName, nameText)) &&
                // username search
                (string.IsNullOrWhiteSpace(usernameText) ||
                    Contains(u.Username, usernameText)) &&
                // role: the first choice means "All"
                (!filterRole || u.Role == roleName) &&
                // status: 0 means "All"
                (statusId == 0 || u.StatusId == statusId))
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

        NameSearchBox.Clear();
        UsernameSearchBox.Clear();
        RoleFilterCombo.SelectedIndex = 0;
        StatusFilterCombo.SelectedIndex = 0;

        _isLoading = false;

        ApplyFilters();
    }
}