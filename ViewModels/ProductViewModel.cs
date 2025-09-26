using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using UaiDasTpn3Pt2.Models;
using UaiDasTpn3Pt2.Services;

namespace UaiDasTpn3Pt2.ViewModels;

public class ProductViewModel : ViewModelBase
{
    private readonly ProductService _productService;

    private ObservableCollection<Product> _products = new();
    private ObservableCollection<Category> _categories = new();
    private Product? _selectedProduct;
    private string _searchText = string.Empty;

    // Form properties with new naming convention
    private string _productName = string.Empty;
    private string _productDescription = string.Empty;
    private string _productPrice = string.Empty;
    private string _productStock = string.Empty;

    private Category? _selectedCategory;
    private string _message = string.Empty;
    private bool _isEditing;

    // Constructor for runtime
    public ProductViewModel(ProductService productService)
    {
        _productService = productService;

        // Updated command names to match the view - using simple commands without generic parameters
        SearchCommand = new AsyncRelayCommand(SearchProductsAsync);
        EditProductCommand = new RelayCommand(EditSelectedProduct, () => SelectedProduct != null);
        DeleteProductCommand = new RelayCommand(DeleteSelectedProduct, () => SelectedProduct != null);
        SaveProductCommand = new AsyncRelayCommand(SaveProductAsync);
        CancelEditCommand = new RelayCommand(CancelEdit);

        LoadDataCommand = new AsyncRelayCommand(LoadDataAsync);
        LoadDataCommand.Execute(null);
    }

    public ObservableCollection<Product> Products
    {
        get => _products;
        set => SetProperty(ref _products, value);
    }

    public ObservableCollection<Category> Categories
    {
        get => _categories;
        set => SetProperty(ref _categories, value);
    }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set => SetProperty(ref _selectedProduct, value);
    }

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    // Form properties with new names expected by the view
    public string ProductName
    {
        get => _productName;
        set => SetProperty(ref _productName, value);
    }

    public string ProductDescription
    {
        get => _productDescription;
        set => SetProperty(ref _productDescription, value);
    }

    public string ProductPrice
    {
        get => _productPrice;
        set => SetProperty(ref _productPrice, value);
    }

    public string ProductStock
    {
        get => _productStock;
        set => SetProperty(ref _productStock, value);
    }

    public Category? SelectedCategory
    {
        get => _selectedCategory;
        set => SetProperty(ref _selectedCategory, value);
    }

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public bool IsEditing
    {
        get => _isEditing;
        set
        {
            SetProperty(ref _isEditing, value);
            OnPropertyChanged(nameof(FormTitle));
            OnPropertyChanged(nameof(SaveButtonText));
        }
    }

    // Calculated properties for the view
    public string FormTitle => IsEditing ? "Editar Producto" : "Nuevo Producto";
    public string SaveButtonText => IsEditing ? "Actualizar" : "Crear";

    // Commands with updated names
    public ICommand SearchCommand { get; }
    public ICommand EditProductCommand { get; }
    public ICommand DeleteProductCommand { get; }
    public ICommand SaveProductCommand { get; }
    public ICommand CancelEditCommand { get; }
    private ICommand LoadDataCommand { get; }

    private async Task LoadDataAsync()
    {
        try
        {
            List<Product> products = await _productService.GetAllProductsAsync();
            List<Category> categories = await _productService.GetAllCategoriesAsync();

            Products = new ObservableCollection<Product>(products);
            Categories = new ObservableCollection<Category>(categories);
        }
        catch (Exception ex)
        {
            Message = $"Error al cargar datos: {ex.Message}";
        }
    }

    private async Task SearchProductsAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            await LoadDataAsync();
            return;
        }

        try
        {
            List<Product> products = await _productService.SearchProductsAsync(SearchText);
            Products = new ObservableCollection<Product>(products);
        }
        catch (Exception ex)
        {
            Message = $"Error en la búsqueda: {ex.Message}";
        }
    }

    private void EditSelectedProduct()
    {
        if (SelectedProduct == null)
        {
            return;
        }

        IsEditing = true;

        ProductName = SelectedProduct.Name;
        ProductDescription = SelectedProduct.Description;
        ProductPrice = SelectedProduct.Price.ToString("F2");
        ProductStock = SelectedProduct.Stock.ToString();
        SelectedCategory = Categories.FirstOrDefault(c => c.Id == SelectedProduct.CategoryId);
    }

    private async void DeleteSelectedProduct()
    {
        if (SelectedProduct == null)
        {
            return;
        }

        try
        {
            bool success = await _productService.DeleteProductAsync(SelectedProduct.Id);
            if (success)
            {
                Products.Remove(SelectedProduct);
                Message = "Producto eliminado exitosamente.";
                SelectedProduct = null;
            }
            else
            {
                Message = "Error al eliminar el producto.";
            }
        }
        catch (Exception ex)
        {
            Message = $"Error al eliminar producto: {ex.Message}";
        }
    }

    private async Task SaveProductAsync()
    {
        if (!ValidateForm())
        {
            return;
        }

        try
        {
            if (IsEditing && SelectedProduct != null)
            {
                // Update existing product
                SelectedProduct.Name = ProductName;
                SelectedProduct.Description = ProductDescription;
                SelectedProduct.Price = decimal.Parse(ProductPrice);
                SelectedProduct.Stock = int.Parse(ProductStock);
                SelectedProduct.CategoryId = SelectedCategory!.Id;

                bool success = await _productService.UpdateProductAsync(SelectedProduct);
                if (success)
                {
                    Message = "Producto actualizado exitosamente.";
                    await LoadDataAsync(); // Refresh the list
                    CancelEdit();
                }
                else
                {
                    Message = "Error al actualizar el producto.";
                }
            }
            else
            {
                // Create new product
                var product = new Product
                {
                    Name = ProductName,
                    Description = ProductDescription,
                    Price = decimal.Parse(ProductPrice),
                    Stock = int.Parse(ProductStock),
                    CategoryId = SelectedCategory!.Id,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                bool success = await _productService.CreateProductAsync(product);
                if (success)
                {
                    Message = "Producto creado exitosamente.";
                    await LoadDataAsync(); // Refresh the list
                    ClearForm();
                }
                else
                {
                    Message = "Error al crear el producto.";
                }
            }
        }
        catch (Exception ex)
        {
            Message = $"Error al guardar producto: {ex.Message}";
        }
    }

    private bool ValidateForm()
    {
        if (string.IsNullOrWhiteSpace(ProductName))
        {
            Message = "El nombre del producto es requerido.";
            return false;
        }

        if (!decimal.TryParse(ProductPrice, out decimal price) || price < 0)
        {
            Message = "Ingrese un precio válido.";
            return false;
        }

        if (!int.TryParse(ProductStock, out int stock) || stock < 0)
        {
            Message = "Ingrese un stock válido.";
            return false;
        }

        if (SelectedCategory == null)
        {
            Message = "Seleccione una categoría.";
            return false;
        }

        return true;
    }

    private void CancelEdit()
    {
        IsEditing = false;
        SelectedProduct = null;
        ClearForm();
    }

    private void ClearForm()
    {
        ProductName = string.Empty;
        ProductDescription = string.Empty;
        ProductPrice = string.Empty;
        ProductStock = string.Empty;
        SelectedCategory = null;
        Message = string.Empty;
    }
}
