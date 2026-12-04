using System;
using Client.Factories;
using Client.Interfaces;
using Client.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Client.Helpers;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection collention)
    {
        collention.AddSingleton<MainWindowViewModel>();
        collention.AddSingleton<IPageViewFactory, PageViewFactory>();
    }
}
