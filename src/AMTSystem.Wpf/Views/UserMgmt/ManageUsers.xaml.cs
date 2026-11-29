using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

using AMTSystem.Core.Models;
using AMTSystem.Data.Repositories;

namespace AMTSystem.Wpf.Views.UserMgmt;

public partial class ManageUsers : UserControl
{
    private List<User> _allUsers = new();
    private User? _selectedUser;
    private bool _isLoading = false;

    public ManageUsers()
    {
        InitializeComponent();

        Loaded += ManageUsers_Loaded;
    }

    // ==========================================
    // PAGE LOADING
    // ==========================================

    private void ManageUsers_Loaded(object sender, RoutedEventArgs e)
    {
        LoadDropdowns();
        LoadUsers();

        UserGrid.ItemsSource = _allUsers;

        EditForm.IsEnabled = false;
        SaveButton.IsEnabled = false;
    }

    private void LoadDropdowns()
    {
        try
        {
            RoleCombo.DisplayMemberPath = "Role";
            RoleCombo.SelectedValuePath = "Id";
            RoleCombo.ItemsSource = UserRepository.GetRoles();

            StatusCombo.DisplayMemberPath = "Status";
            StatusCombo.SelectedValuePath = "Id";
            StatusCombo.ItemsSource = UserRepository.GetStatuses();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not load roles and statuses: " + ex.Message,
                "Database Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void LoadUsers()
    {
        try
        {
            _allUsers = UserRepository.GetUsers()
    .Where(u => !string.Equals(u.Status, "Archived", StringComparison.OrdinalIgnoreCase))
    .ToList();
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
    // USER SEARCH
    // ==========================================

    private void UserSearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        ApplySearch();
    }

    private void ApplySearch()
    {
        string searchText = UserSearchBox.Text.Trim();

        UserGrid.ItemsSource = string.IsNullOrWhiteSpace(searchText)
            ? _allUsers
            : _allUsers
                .Where(u =>
                    Contains(u.FullName, searchText) ||
                    Contains(u.Username, searchText) ||
                    Contains(u.Role, searchText))
                .ToList();
    }

    private static bool Contains(string? source, string searchText)
    {
        return source?.Contains(
            searchText,
            StringComparison.OrdinalIgnoreCase) ?? false;
    }

    // ==========================================
    // SELECT USER
    // ==========================================

    private void SelectUserButton_Click(object sender, RoutedEventArgs e)
    {
        if (UserGrid.SelectedItem is not User user)
        {
            MessageBox.Show(
                "Please select a user first.",
                "No Selection",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        _selectedUser = user;

        LoadFormFromUser(user);
    }

    // ==========================================
    // LOAD USER DETAILS INTO FORM
    // ==========================================

    private void LoadFormFromUser(User user)
    {
        _isLoading = true;

        FirstNameBox.Text = user.FirstName;
        MiddleNameBox.Text = user.MiddleName;
        LastNameBox.Text = user.LastName;
        UsernameBox.Text = user.Username;

        RoleCombo.SelectedValue = user.RoleId;
        StatusCombo.SelectedValue = user.StatusId;

        _isLoading = false;

        EditForm.IsEnabled = true;

        ArchiveButton.IsEnabled = !string.Equals(
            user.Status, "Archived", StringComparison.OrdinalIgnoreCase);

        RefreshSaveButton();
    }

    // ==========================================
    // DETECT FORM CHANGES
    // ==========================================

    private void FormTextChanged(object sender, TextChangedEventArgs e)
    {
        RefreshSaveButton();
    }

    private void FormSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        RefreshSaveButton();
    }

    private void RefreshSaveButton()
    {
        if (_isLoading || _selectedUser == null)
            return;

        int? roleId = RoleCombo.SelectedValue as int?;
        int? statusId = StatusCombo.SelectedValue as int?;

        bool hasChanges =
            FirstNameBox.Text.Trim() != _selectedUser.FirstName ||
            MiddleNameBox.Text.Trim() != (_selectedUser.MiddleName ?? "") ||
            LastNameBox.Text.Trim() != _selectedUser.LastName ||
            roleId != _selectedUser.RoleId ||
            statusId != _selectedUser.StatusId;

        SaveButton.IsEnabled = hasChanges;
    }

    // ==========================================
    // SAVE CHANGES
    // ==========================================

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedUser == null)
            return;

        if (RoleCombo.SelectedValue is not int roleId)
        {
            MessageBox.Show(
                "Please select a role.",
                "Validation Error",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        if (StatusCombo.SelectedValue is not int statusId)
        {
            MessageBox.Show(
                "Please select a status.",
                "Validation Error",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        // Build the updated record from the form
        User updated = new User
        {
            Id = _selectedUser.Id,
            Username = _selectedUser.Username,
            FirstName = FirstNameBox.Text.Trim(),
            MiddleName = string.IsNullOrWhiteSpace(MiddleNameBox.Text)
                ? null
                : MiddleNameBox.Text.Trim(),
            LastName = LastNameBox.Text.Trim(),
            RoleId = roleId,
            StatusId = statusId
        };

        // Use the rules already written in the User model
        List<string> errors = updated.Validate();

        if (errors.Count > 0)
        {
            MessageBox.Show(
                string.Join(Environment.NewLine, errors),
                "Validation Error",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        try
        {
            UserRepository.UpdateUser(updated);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not save changes: " + ex.Message,
                "Database Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            return;
        }

        // Reload from the database so the list shows the new values
        int savedId = updated.Id;

        LoadUsers();
        ApplySearch();

        _selectedUser = _allUsers.FirstOrDefault(u => u.Id == savedId);

        if (_selectedUser != null)
            LoadFormFromUser(_selectedUser);
        else
            ClearForm();

        MessageBox.Show(
            "User updated successfully.",
            "Saved",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    // ==========================================
    // CLEAR THE FORM
    // ==========================================

    private void ClearForm()
    {
        _isLoading = true;

        _selectedUser = null;

        FirstNameBox.Clear();
        MiddleNameBox.Clear();
        LastNameBox.Clear();
        UsernameBox.Clear();
        RoleCombo.SelectedIndex = -1;
        StatusCombo.SelectedIndex = -1;

        EditForm.IsEnabled = false;
        SaveButton.IsEnabled = false;
        ArchiveButton.IsEnabled = false;

        _isLoading = false;
    }

    // ==========================================
    // ARCHIVE USER
    // ==========================================

    private void ArchiveButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedUser == null)
            return;

        // Find the "Archived" status from the list loaded from the database
        User? archivedStatus =
            (StatusCombo.ItemsSource as IEnumerable<User>)
            ?.FirstOrDefault(s =>
                string.Equals(s.Status, "Archived", StringComparison.OrdinalIgnoreCase));

        if (archivedStatus == null)
        {
            MessageBox.Show(
                "There is no 'Archived' status in the database.",
                "Missing Status",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        MessageBoxResult confirm = MessageBox.Show(
            $"Archive {_selectedUser.FullName}?",
            "Confirm Archive",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (confirm != MessageBoxResult.Yes)
            return;

        // Use the saved record, so unsaved edits on the form are not included
        User updated = new User
        {
            Id = _selectedUser.Id,
            Username = _selectedUser.Username,
            FirstName = _selectedUser.FirstName,
            MiddleName = _selectedUser.MiddleName,
            LastName = _selectedUser.LastName,
            RoleId = _selectedUser.RoleId,
            StatusId = archivedStatus.Id
        };

        List<string> errors = updated.Validate();

        if (errors.Count > 0)
        {
            MessageBox.Show(
                string.Join(Environment.NewLine, errors),
                "Validation Error",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        try
        {
            UserRepository.UpdateUser(updated);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not archive user: " + ex.Message,
                "Database Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            return;
        }

        LoadUsers();
        ApplySearch();
        ClearForm();

        MessageBox.Show(
            "User archived successfully.",
            "Archived",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    // ==========================================
    // CANCEL CHANGES
    // ==========================================

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedUser == null)
        {
            EditForm.IsEnabled = false;
            return;
        }

        LoadFormFromUser(_selectedUser);
    }
}