using System;
using Client.Enums;
using Client.Factories;
using Client.Interfaces;
using Client.ViewModels;
using Core.Interfaces;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Client.Helpers;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection collection)
    {
        collection.AddSingleton<MainWindowViewModel>();

        collection.AddSingleton<IPageViewFactory, PageViewFactory>();

        collection.AddTransient<HomeViewModel>();
        collection.AddTransient<SuppliersViewModel>();
        collection.AddTransient<AddSupplierViewModel>();
        collection.AddTransient<IngredientsViewModel>();
        collection.AddTransient<AddIngredientViewModel>();
        collection.AddTransient<EditIngredientViewModel>();

        collection.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        collection.AddSingleton<Func<PageViewsEnum, ViewModelBase>>(c =>
            name =>
                name switch
                {
                    PageViewsEnum.Home => c.GetRequiredService<HomeViewModel>(),

                    PageViewsEnum.Suppliers => c.GetRequiredService<SuppliersViewModel>(),

                    PageViewsEnum.AddSupplier => c.GetRequiredService<AddSupplierViewModel>(),

                    PageViewsEnum.Ingredients => c.GetRequiredService<IngredientsViewModel>(),

                    PageViewsEnum.AddIngredient => c.GetRequiredService<AddIngredientViewModel>(),

                    PageViewsEnum.EditIngredient => c.GetRequiredService<EditIngredientViewModel>(),

                    _ => throw new InvalidOperationException(),
                }
        );
    }
}
