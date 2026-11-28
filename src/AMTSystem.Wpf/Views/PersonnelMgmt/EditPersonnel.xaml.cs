using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

using AMTSystem.Core.Models;
using AMTSystem.Data.Repositories;

namespace AMTSystem.Wpf.Views.PersonnelMgmt;

public partial class EditPersonnel : UserControl
{
    private List<Personnel> _allPersonnel = new();
    private Personnel? _selectedPersonnel;
    private bool _isLoading = false;

    public EditPersonnel()
    {
        InitializeComponent();

        Loaded += EditPersonnel_Loaded;
    }

    // ==========================================
    // PAGE LOADING
    // ==========================================

    private void EditPersonnel_Loaded(object sender, RoutedEventArgs e)
    {
        LoadLookups();
        LoadPersonnel();

        PersonnelGrid.ItemsSource = _allPersonnel;

        EditForm.IsEnabled = false;
        SaveButton.IsEnabled = false;
    }

    private void LoadLookups()
    {
        try
        {
            DepartmentCombo.ItemsSource = PersonnelRepository.GetDepartments();
            StatusCombo.ItemsSource = PersonnelRepository.GetAccountStatuses();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not load departments and statuses: " + ex.Message,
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
                "Could not load personnel records: " + ex.Message,
                "Database Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            _allPersonnel = new List<Personnel>();
        }
    }

    // ==========================================
    // PERSONNEL SEARCH
    // ==========================================

    private void PersonnelSearchBox_TextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        ApplySearch();
    }

    private void ApplySearch()
    {
        string searchText = PersonnelSearchBox.Text.Trim();

        PersonnelGrid.ItemsSource = string.IsNullOrWhiteSpace(searchText)
            ? _allPersonnel
            : _allPersonnel
                .Where(p =>
                    Contains(p.EmployeeNo, searchText) ||
                    Contains(p.FullName, searchText) ||
                    Contains(p.Department, searchText))
                .ToList();
    }

    private static bool Contains(string? source, string searchText)
    {
        return source?.Contains(
            searchText,
            StringComparison.OrdinalIgnoreCase) ?? false;
    }

    // ==========================================
    // SELECT PERSONNEL
    // ==========================================

    private void SelectPersonnelButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (PersonnelGrid.SelectedItem is not Personnel personnel)
        {
            MessageBox.Show(
                "Please select personnel to edit.",
                "No Selection",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        _selectedPersonnel = personnel;

        LoadFormFromPersonnel(personnel);
    }

    // ==========================================
    // LOAD PERSONNEL DETAILS INTO FORM
    // ==========================================

    private void LoadFormFromPersonnel(Personnel personnel)
    {
        _isLoading = true;

        EmployeeNoBox.Text = personnel.EmployeeNo;
        FirstNameBox.Text = personnel.FirstName;
        MiddleNameBox.Text = personnel.MiddleName;
        LastNameBox.Text = personnel.LastName;

        DepartmentCombo.SelectedValue = personnel.DepartmentId;
        StatusCombo.SelectedValue = personnel.StatusId;

        _isLoading = false;

        EditForm.IsEnabled = true;

        RefreshSaveButton();
    }

    // ==========================================
    // DETECT FORM CHANGES
    // ==========================================

    private void FormTextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        RefreshSaveButton();
    }

    private void FormSelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        RefreshSaveButton();
    }

    private void RefreshSaveButton()
    {
        if (_isLoading || _selectedPersonnel == null)
            return;

        int? departmentId = DepartmentCombo.SelectedValue as int?;
        int? statusId = StatusCombo.SelectedValue as int?;

        bool hasChanges =
            FirstNameBox.Text.Trim() != _selectedPersonnel.FirstName ||
            MiddleNameBox.Text.Trim() != (_selectedPersonnel.MiddleName ?? "") ||
            LastNameBox.Text.Trim() != _selectedPersonnel.LastName ||
            departmentId != _selectedPersonnel.DepartmentId ||
            statusId != _selectedPersonnel.StatusId;

        SaveButton.IsEnabled = hasChanges;
    }

    // ==========================================
    // SAVE CHANGES
    // ==========================================

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedPersonnel == null)
            return;

        if (DepartmentCombo.SelectedValue is not int departmentId)
        {
            MessageBox.Show(
                "Please select a department.",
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
        Personnel updated = new Personnel
        {
            Id = _selectedPersonnel.Id,
            EmployeeNo = _selectedPersonnel.EmployeeNo,
            FirstName = FirstNameBox.Text.Trim(),
            MiddleName = string.IsNullOrWhiteSpace(MiddleNameBox.Text)
                ? null
                : MiddleNameBox.Text.Trim(),
            LastName = LastNameBox.Text.Trim(),
            DepartmentId = departmentId,
            StatusId = statusId
        };

        // Use the rules already written in the Personnel model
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
            PersonnelRepository.UpdatePersonnel(updated);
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

        LoadPersonnel();
        ApplySearch();

        _selectedPersonnel = _allPersonnel.FirstOrDefault(p => p.Id == savedId);

        if (_selectedPersonnel != null)
            LoadFormFromPersonnel(_selectedPersonnel);

        MessageBox.Show(
            "Personnel updated successfully.",
            "Saved",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    // ==========================================
    // CANCEL CHANGES
    // ==========================================

    private void CancelButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (_selectedPersonnel == null)
            return;

        LoadFormFromPersonnel(_selectedPersonnel);
    }
}