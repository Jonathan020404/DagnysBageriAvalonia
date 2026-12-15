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

public partial class AddIngredientViewModel : ViewModelBase
{
    private readonly IGenericRepository<Ingredient>? _ingredientRepo;
    private readonly IGenericRepository<Supplier>? _supplierRepo;

    [ObservableProperty]
    public partial string ItemNumber { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string IngredientName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial decimal MinStock { get; set; }

    [ObservableProperty]
    public partial decimal Price { get; set; }

    [ObservableProperty]
    public partial int? SelectedSupplierId { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDTO> Suppliers { get; set; } = [];

    public AddIngredientViewModel()
    {
        PageTitle = "Lägg till råvara";
    }

    public AddIngredientViewModel(
        IGenericRepository<Ingredient> ingredientRepo,
        IGenericRepository<Supplier> supplierRepo
    )
    {
        _ingredientRepo = ingredientRepo;
        _supplierRepo = supplierRepo;

        PageTitle = "Lägg till råvara";
        Init();
    }

    private async void Init()
    {
        await LoadSuppliers();
    }

    private async Task LoadSuppliers()
    {
        try
        {
            if (_supplierRepo is not null)
            {
                var entities = await _supplierRepo.ListAsync(new SupplierSpecification(null, null));

                Suppliers = new ObservableCollection<SupplierListDTO>(
                    entities.Select(s => s.MapTo()).ToList()
                );
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    [RelayCommand]
    private async Task Save()
    {
        if (_ingredientRepo is null || _supplierRepo is null)
            return;

        if (
            string.IsNullOrWhiteSpace(ItemNumber)
            || string.IsNullOrWhiteSpace(IngredientName)
            || SelectedSupplierId is null
            || MinStock < 0
            || Price < 0
        )
        {
            Console.WriteLine("Kontrollera alla fält.");
            return;
        }

        try
        {
            var supplier = await _supplierRepo.FindByIdAsync(SelectedSupplierId.Value);

            if (supplier is null)
            {
                Console.WriteLine("Leverantören finns inte.");
                return;
            }

            Ingredient ingredient = new()
            {
                ItemNumber = ItemNumber.Trim(),
                IngredientName = IngredientName.Trim(),
                MinStock = MinStock,
                SupplierIngredient = new() { SupplierId = supplier.Id, Price = Price },
            };

            _ingredientRepo.Add(ingredient);

            if (await _ingredientRepo.SaveAllAsync())
            {
                Console.WriteLine("Råvaran sparades.");
                ClearData();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void ClearData()
    {
        ItemNumber = string.Empty;
        IngredientName = string.Empty;
        MinStock = 0;
        Price = 0;
        SelectedSupplierId = null;
    }
}
