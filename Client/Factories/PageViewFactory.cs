using System;
using Client.Enums;
using Client.Interfaces;
using Client.ViewModels;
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

    // private readonly Func<PageViewsEnum, int, ViewModelBase> _pageFactory;
    // private readonly Func<PageViewsEnum, ViewModelBase> _page;

    // public PageViewFactory(Func<PageViewsEnum, int, ViewModelBase> pageFactory)
    // {
    //     _pageFactory = pageFactory;
    // }

    // public PageViewFactory(Func<PageViewsEnum, ViewModelBase> pageFactory)
    // {
    //     _page = pageFactory;
    // }

    public ViewModelBase LoadPageViewModel(PageViewsEnum page)
    {
        return pageFactory.Invoke(page);
    }
    public ViewModelBase LoadPageViewModel(PageViewsEnum page, int id)
    {
        return pageFactory.Invoke(page);
    }

}
