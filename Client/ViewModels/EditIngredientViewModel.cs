using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specification;

namespace Client.ViewModels;

public partial class EditIngredientViewModel : ViewModelBase
{
    private readonly IGenericRepository<Ingredient>? _ingredientRepo;
    private readonly IGenericRepository<Supplier>? _supplierRepo;
    private readonly IGenericRepository<SupplierIngredient>? _supplierIngredientRepo;

    private int _ingredientId;

    [ObservableProperty]
    public partial string IngredientName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial decimal Price { get; set; }

    [ObservableProperty]
    public partial int? SelectedSupplierId { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDTO> Suppliers { get; set; } = [];

    public EditIngredientViewModel()
    {
        PageTitle = "Uppdatera råvara";
    }

    public EditIngredientViewModel(
        IGenericRepository<Ingredient> ingredientRepo,
        IGenericRepository<Supplier> supplierRepo,
        IGenericRepository<SupplierIngredient> supplierIngredientRepo
    )
    {
        _ingredientRepo = ingredientRepo;
        _supplierRepo = supplierRepo;
        _supplierIngredientRepo = supplierIngredientRepo;

        PageTitle = "Uppdatera råvara";
    }

    public async void Init(int id)
    {
        _ingredientId = id;
        await LoadSuppliers();
        await GetIngredient();
    }

    private async Task LoadSuppliers()
    {
        if (_supplierRepo is null)
            return;

        var entities = await _supplierRepo.ListAsync(new SupplierSpecification(null, null));

        Suppliers = new ObservableCollection<SupplierListDTO>(
            entities.Select(s => s.MapTo()).ToList()
        );
    }

    private async Task GetIngredient()
    {
        if (_ingredientRepo is null)
            return;

        try
        {
            var ingredients = await _ingredientRepo.ListAsync(
                new IngredientSpecification(null, null)
            );

            var ingredient = ingredients.FirstOrDefault(x => x.Id == _ingredientId);

            if (ingredient is null)
                return;

            IngredientName = ingredient.IngredientName;
            Price = ingredient.SupplierIngredient?.Price ?? 0;
            SelectedSupplierId = ingredient.SupplierIngredient?.SupplierId;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    [RelayCommand]
    private async Task Save()
    {
        if (_ingredientRepo is null || _supplierRepo is null || _supplierIngredientRepo is null)
            return;

        if (Price < 0)
        {
            return;
        }

        try
        {
            var ingredients = await _ingredientRepo.ListAsync(
                new IngredientSpecification(null, null)
            );

            var ingredient = ingredients.FirstOrDefault(x => x.Id == _ingredientId);

            if (ingredient is null)
                return;

            if (SelectedSupplierId is not null)
            {
                var supplier = await _supplierRepo.FindByIdAsync(SelectedSupplierId.Value);

                if (supplier is null)
                {
                    return;
                }
            }

            if (ingredient.SupplierIngredient is null)
            {
                var supplierIngredient = new SupplierIngredient
                {
                    IngredientId = ingredient.Id,
                    SupplierId = SelectedSupplierId,
                    Price = Price,
                };

                _supplierIngredientRepo.Add(supplierIngredient);
            }
            else
            {
                ingredient.SupplierIngredient.Price = Price;
                ingredient.SupplierIngredient.SupplierId = SelectedSupplierId;
            }

            if (await _ingredientRepo.SaveAllAsync())
            {
                Console.WriteLine("Råvaran uppdaterades.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
