using Avalonia.Controls;
using Avalonia.Interactivity;
using UaiDasTpn3Pt2.Models;
using UaiDasTpn3Pt2.ViewModels;

namespace UaiDasTpn3Pt2.Views;

public partial class ProductView : UserControl
{
    public ProductView()
    {
        InitializeComponent();
    }

    private void EditProduct_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is Product product && DataContext is ProductViewModel viewModel)
        {
            // Set the selected product and trigger edit
            viewModel.SelectedProduct = product;
            viewModel.EditProductCommand.Execute(null);
        }
    }

    private void DeleteProduct_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is Product product && DataContext is ProductViewModel viewModel)
        {
            // Set the selected product and trigger delete
            viewModel.SelectedProduct = product;
            viewModel.DeleteProductCommand.Execute(null);
        }
    }
}
