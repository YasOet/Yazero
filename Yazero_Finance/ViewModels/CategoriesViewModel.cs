using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Yazero_Finance.Models;
using Yazero_Finance.Services;

namespace Yazero_Finance.ViewModels;

public partial class CategoriesViewModel : ObservableObject
{
    private readonly DatabaseService databaseService;

    public ObservableCollection<Category> Categories { get; } = new();

    public CategoriesViewModel(DatabaseService databaseService)
    {
        this.databaseService = databaseService;
    }

    public async Task LoadCategoriesAsync()
    {
        var categories = await databaseService.GetCategoriesAsync();

        Categories.Clear();

        foreach (var category in categories)
        {
            Categories.Add(category);
        }
    }

    [RelayCommand]
    private async Task AddCategoryAsync()
    {
        var categoryName = await Shell.Current.DisplayPromptAsync(
            "Kategorie hinzufügen",
            "Name der neuen Kategorie:");

        if (string.IsNullOrWhiteSpace(categoryName))
            return;

        var normalizedName = categoryName.Trim();

        var existingCategory = Categories.FirstOrDefault(category =>
            category.Name.Equals(
                normalizedName,
                StringComparison.OrdinalIgnoreCase));

        if (existingCategory is not null)
        {
            await Shell.Current.DisplayAlertAsync(
                "Kategorie bereits vorhanden",
                $"Die Kategorie „{normalizedName}“ existiert bereits.",
                "OK");

            return;
        }

        var categoryType = await Shell.Current.DisplayActionSheetAsync(
            "Kategorie-Typ auswählen",
            "Abbrechen",
            null,
            "Einnahme",
            "Ausgabe");

        if (categoryType == "Abbrechen" || string.IsNullOrWhiteSpace(categoryType))
            return;

        var transactionType = categoryType == "Einnahme"
            ? TransactionType.Income
            : TransactionType.Expense;

        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = normalizedName,
            Type = transactionType
        };

        await databaseService.SaveCategoryAsync(category);

        await LoadCategoriesAsync();
    }
    [RelayCommand]
    private async Task EditCategoryAsync(Category category)
    {
        var categoryName = await Shell.Current.DisplayPromptAsync(
            "Kategorie bearbeiten",
            "Name der Kategorie:",
            initialValue: category.Name);

        if (string.IsNullOrWhiteSpace(categoryName))
            return;

        var normalizedName = categoryName.Trim();

        var existingCategory = Categories.FirstOrDefault(existing =>
            existing.Id != category.Id &&
            existing.Name.Equals(
                normalizedName,
                StringComparison.OrdinalIgnoreCase));

        if (existingCategory is not null)
        {
            await Shell.Current.DisplayAlertAsync(
                "Kategorie bereits vorhanden",
                $"Die Kategorie „{normalizedName}“ existiert bereits.",
                "OK");

            return;
        }

        var categoryType = await Shell.Current.DisplayActionSheetAsync(
            "Kategorie-Typ auswählen",
            "Abbrechen",
            null,
            "Einnahme",
            "Ausgabe");

        if (categoryType == "Abbrechen" || string.IsNullOrWhiteSpace(categoryType))
            return;

        category.Name = normalizedName;

        category.Type = categoryType == "Einnahme"
            ? TransactionType.Income
            : TransactionType.Expense;

        await databaseService.SaveCategoryAsync(category);

        await LoadCategoriesAsync();
    }

    [RelayCommand]
    private async Task DeactivateCategoryAsync(Category category)
    {
        var shouldDeactivate = await Shell.Current.DisplayAlertAsync(
            "Kategorie deaktivieren",
            $"Möchtest du die Kategorie „{category.Name}“ wirklich deaktivieren?",
            "Deaktivieren",
            "Abbrechen");

        if (!shouldDeactivate)
            return;

        await databaseService.DeactivateCategoryAsync(category);

        await LoadCategoriesAsync();
    }
}