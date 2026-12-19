using System;
using Client.Enums;
using Client.Interfaces;
using Client.ViewModels;
using Core.Entities;
using Core.Interfaces;
using Infrastructure.Repositories;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Client.Factories;

public class PageViewFactory(Func<PageViewsEnum, ViewModelBase> pageFactory) : IPageViewFactory
{
    // public ViewModelBase LoadPageViewModel(PageViewsEnum pageEnum)
    // {
    //     return pageEnum switch
    //     {
    //         PageViewsEnum.Home => new HomeViewModel(),
    //         PageViewsEnum.Ingredient => new IngredientViewModel(),
    //         PageViewsEnum.Supplier => new SupplierViewModel(),

    //         _ => throw new InvalidOperationException("Det fanns inte det du ville ha")
    //     };
    // }

    public ViewModelBase LoadPageViewModel(PageViewsEnum page)
    {
        return pageFactory.Invoke(page);
    }
    public ViewModelBase LoadPageViewModel(PageViewsEnum page, int id)
    {
        return page switch
        {
            // PageViewsEnum.EditSupplier => new EditSupplierViewModel(),
            _ => throw new InvalidOperationException("Det fanns inte det du ville ha")
        };
    }

}
