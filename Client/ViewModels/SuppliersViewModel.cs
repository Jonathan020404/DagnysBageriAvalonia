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

public partial class SuppliersViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier>? _repo;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDTO> Suppliers { get; set; } = [];

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    public SuppliersViewModel()
    {
        PageTitle = "Leverantörer";
    }

    public SuppliersViewModel(IGenericRepository<Supplier> repo)
    {
        PageTitle = "Leverantörer";
        _repo = repo;
        Init();
    }

    private async void Init()
    {
        await LoadSuppliers();
    }

    [RelayCommand]
    private async Task Search()
    {
        await LoadSuppliers();
    }

    public async Task LoadSuppliers()
    {
        try
        {
            if (_repo is not null)
            {
                var entities = await _repo.ListAsync(new SupplierSpecification(SearchValue, null));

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
    private async Task DeleteSupplier(int id)
    {
        if (_repo is null)
            return;

        try
        {
            var supplier = await _repo.FindByIdAsync(id);

            if (supplier is null)
                return;

            _repo.Delete(supplier);

            if (await _repo.SaveAllAsync())
            {
                await LoadSuppliers();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
