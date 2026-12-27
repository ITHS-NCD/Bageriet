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
    public ViewModelBase LoadPageViewModel(PageViewsEnum page)
    {
        return pageFactory.Invoke(page);
    }

}
