using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using UaiDasTpn3Pt2.Models;
using UaiDasTpn3Pt2.Services;

namespace UaiDasTpn3Pt2.ViewModels;

public class CategoryViewModel : ViewModelBase
{
    private readonly ProductService _productService;

    private ObservableCollection<Category> _categories = new();
    private Category? _selectedCategory;
    private string _name = string.Empty;
    private string _description = string.Empty;
    private string _message = string.Empty;
    private bool _isEditing;

    // Constructor for runtime
    public CategoryViewModel(ProductService productService)
    {
        _productService = productService;

        AddCommand = new AsyncRelayCommand(AddCategoryAsync);
        UpdateCommand = new AsyncRelayCommand(UpdateCategoryAsync, () => IsEditing);
        DeleteCommand = new AsyncRelayCommand(DeleteCategoryAsync, () => SelectedCategory != null);
        CancelCommand = new RelayCommand(CancelEdit);
        EditCommand = new RelayCommand(EditCategory, () => SelectedCategory != null);

        LoadDataCommand = new AsyncRelayCommand(LoadDataAsync);
        LoadDataCommand.Execute(null);
    }

    public ObservableCollection<Category> Categories
    {
        get => _categories;
        set => SetProperty(ref _categories, value);
    }

    public Category? SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            SetProperty(ref _selectedCategory, value);
            ((RelayCommand)EditCommand).RaiseCanExecuteChanged();
        }
    }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public bool IsEditing
    {
        get => _isEditing;
        set => SetProperty(ref _isEditing, value);
    }

    public ICommand AddCommand { get; }
    public ICommand UpdateCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand EditCommand { get; }
    private ICommand LoadDataCommand { get; }

    private async Task LoadDataAsync()
    {
        try
        {
            List<Category> categories = await _productService.GetAllCategoriesAsync();
            Categories = new ObservableCollection<Category>(categories);
        }
        catch (Exception ex)
        {
            Message = $"Error al cargar categorías: {ex.Message}";
        }
    }

    private async Task AddCategoryAsync()
    {
        if (!ValidateForm())
        {
            return;
        }

        try
        {
            var category = new Category
            {
                Name = Name,
                Description = Description
            };

            bool success = await _productService.CreateCategoryAsync(category);
            if (success)
            {
                Message = "Categoría agregada exitosamente.";
                ClearForm();
                await LoadDataAsync();
            }
            else
            {
                Message = "Error al agregar la categoría.";
            }
        }
        catch (Exception ex)
        {
            Message = $"Error: {ex.Message}";
        }
    }

    private async Task UpdateCategoryAsync()
    {
        if (!ValidateForm() || SelectedCategory == null)
        {
            return;
        }

        try
        {
            SelectedCategory.Name = Name;
            SelectedCategory.Description = Description;

            bool success = await _productService.UpdateCategoryAsync(SelectedCategory);
            if (success)
            {
                Message = "Categoría actualizada exitosamente.";
                CancelEdit();
                await LoadDataAsync();
            }
            else
            {
                Message = "Error al actualizar la categoría.";
            }
        }
        catch (Exception ex)
        {
            Message = $"Error: {ex.Message}";
        }
    }

    private async Task DeleteCategoryAsync()
    {
        if (SelectedCategory == null)
        {
            return;
        }

        try
        {
            bool success = await _productService.DeleteCategoryAsync(SelectedCategory.Id);
            if (success)
            {
                Message = "Categoría eliminada exitosamente.";
                SelectedCategory = null;
                await LoadDataAsync();
            }
            else
            {
                Message = "Error al eliminar la categoría. Verifique que no tenga productos asociados.";
            }
        }
        catch (Exception ex)
        {
            Message = $"Error: {ex.Message}";
        }
    }

    private void EditCategory()
    {
        if (SelectedCategory == null)
        {
            return;
        }

        Name = SelectedCategory.Name;
        Description = SelectedCategory.Description;
        IsEditing = true;
    }

    private void CancelEdit()
    {
        ClearForm();
        IsEditing = false;
        SelectedCategory = null;
    }

    private void ClearForm()
    {
        Name = string.Empty;
        Description = string.Empty;
    }

    private bool ValidateForm()
    {
        if (!string.IsNullOrWhiteSpace(Name))
        {
            return true;
        }

        Message = "El nombre es requerido.";
        return false;

    }
}
