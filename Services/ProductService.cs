using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UaiDasTpn3Pt2.DataAccess;
using UaiDasTpn3Pt2.Models;

namespace UaiDasTpn3Pt2.Services;

public class ProductService(
    ProductRepository productRepository,
    CategoryRepository categoryRepository,
    ActivityLogRepository logRepository,
    AuthService authService)
{
    // Product Operations
    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await productRepository.GetAllAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await productRepository.GetByIdAsync(id);
    }

    public async Task<bool> CreateProductAsync(Product product)
    {
        if (!authService.IsLoggedIn)
        {
            return false;
        }

        bool result = await productRepository.CreateAsync(product);
        if (result)
        {
            await logRepository.LogActivityAsync("Product Created", authService.CurrentUser!.Username, $"Created product: {product.Name}");
        }

        return result;
    }

    public async Task<bool> UpdateProductAsync(Product product)
    {
        if (!authService.IsLoggedIn)
        {
            return false;
        }

        bool result = await productRepository.UpdateAsync(product);
        if (result)
        {
            await logRepository.LogActivityAsync("Product Updated", authService.CurrentUser!.Username, $"Updated product: {product.Name}");
        }

        return result;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        if (!authService.IsLoggedIn)
        {
            return false;
        }

        Product? product = await productRepository.GetByIdAsync(id);
        if (product == null)
        {
            return false;
        }

        bool result = await productRepository.DeleteAsync(id);
        if (result)
        {
            await logRepository.LogActivityAsync("Product Deleted", authService.CurrentUser!.Username, $"Deleted product: {product.Name}");
        }

        return result;
    }

    public async Task<List<Product>> GetProductsByCategoryAsync(int categoryId)
    {
        return await productRepository.GetByCategoryAsync(categoryId);
    }

    public async Task<List<Product>> SearchProductsAsync(string searchTerm)
    {
        return await productRepository.SearchAsync(searchTerm);
    }

    // Category Operations
    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        return await categoryRepository.GetAllAsync();
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        return await categoryRepository.GetByIdAsync(id);
    }

    public async Task<bool> CreateCategoryAsync(Category category)
    {
        if (!authService.IsLoggedIn)
        {
            return false;
        }

        bool result = await categoryRepository.CreateAsync(category);
        if (result)
        {
            await logRepository.LogActivityAsync("Category Created", authService.CurrentUser!.Username, $"Created category: {category.Name}");
        }

        return result;
    }

    public async Task<bool> UpdateCategoryAsync(Category category)
    {
        if (!authService.IsLoggedIn)
        {
            return false;
        }

        bool result = await categoryRepository.UpdateAsync(category);
        if (result)
        {
            await logRepository.LogActivityAsync("Category Updated", authService.CurrentUser!.Username, $"Updated category: {category.Name}");
        }

        return result;
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        if (!authService.IsLoggedIn)
        {
            return false;
        }

        Category? category = await categoryRepository.GetByIdAsync(id);
        if (category == null)
        {
            return false;
        }

        // Check if there are products in this category
        List<Product> products = await productRepository.GetByCategoryAsync(id);
        if (products.Count > 0)
        {
            return false; // Cannot delete category with products
        }

        bool result = await categoryRepository.DeleteAsync(id);
        if (result)
        {
            await logRepository.LogActivityAsync("Category Deleted", authService.CurrentUser!.Username, $"Deleted category: {category.Name}");
        }

        return result;
    }
}
