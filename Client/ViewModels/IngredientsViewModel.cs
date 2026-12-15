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

public partial class IngredientsViewModel : ViewModelBase
{
    private readonly IGenericRepository<Ingredient>? _repo;

    [ObservableProperty]
    public partial ObservableCollection<IngredientListDTO> Ingredients { get; set; } = [];

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    public IngredientsViewModel()
    {
        PageTitle = "Råvaror";
    }

    public IngredientsViewModel(IGenericRepository<Ingredient> repo)
    {
        PageTitle = "Råvaror";
        _repo = repo;
        Init();
    }

    private async void Init()
    {
        await LoadIngredients();
    }

    [RelayCommand]
    private async Task Search()
    {
        await LoadIngredients();
    }

    public async Task LoadIngredients()
    {
        try
        {
            if (_repo is not null)
            {
                var entities = await _repo.ListAsync(
                    new IngredientSpecification(SearchValue, null)
                );

                Ingredients = new ObservableCollection<IngredientListDTO>(
                    entities.Select(i => i.MapTo()).ToList()
                );
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
