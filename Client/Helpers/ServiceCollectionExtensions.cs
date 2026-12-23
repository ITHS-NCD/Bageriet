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
        collection.AddTransient<HomeViewModel>();
        collection.AddTransient<IngredientViewModel>();
        collection.AddTransient<SupplierViewModel>();
        collection.AddTransient<EditSupplierViewModel>();
        collection.AddTransient<EditIngredientViewModel>();
        collection.AddTransient<AddSupplierViewModel>();
        collection.AddTransient<AddIngredientViewModel>();
        collection.AddSingleton<IPageViewFactory, PageViewFactory>();
        collection.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        collection.AddSingleton<Func<PageViewsEnum, ViewModelBase>>(x => name => name switch
        {
            PageViewsEnum.Home => x.GetRequiredService<HomeViewModel>(),
            PageViewsEnum.Supplier => x.GetRequiredService<SupplierViewModel>(),
            PageViewsEnum.Ingredient => x.GetRequiredService<IngredientViewModel>(),
            PageViewsEnum.AddSupplier => x.GetRequiredService<AddSupplierViewModel>(),
            PageViewsEnum.AddIngredient => x.GetRequiredService<AddIngredientViewModel>(),
            PageViewsEnum.EditSupplier => x.GetRequiredService<EditSupplierViewModel>(),
            PageViewsEnum.EditIngredient => x.GetRequiredService<EditIngredientViewModel>(),
            _ => throw new InvalidOperationException()
        });

    }
}
