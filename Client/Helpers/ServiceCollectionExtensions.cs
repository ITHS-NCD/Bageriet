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
        collection.AddSingleton<IPageViewFactory, PageViewFactory>();
        collection.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        collection.AddSingleton<Func<PageViewsEnum, ViewModelBase>>(c => name => name switch
        {
            PageViewsEnum.Home => c.GetRequiredService<HomeViewModel>(),
            PageViewsEnum.Supplier => c.GetRequiredService<SupplierViewModel>(),
            PageViewsEnum.Ingredient => c.GetRequiredService<IngredientViewModel>(),
            _ => throw new InvalidOperationException()
        });
    }
}
