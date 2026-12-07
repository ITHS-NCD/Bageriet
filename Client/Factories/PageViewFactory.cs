using System;
using Client.Enums;
using Client.Interfaces;
using Client.ViewModels;

namespace Client.Factories;

public class PageViewFactory : IPageViewFactory
{
    public ViewModelBase LoadPageViewModel(PageViewsEnum pageEnum)
    {
        return pageEnum switch
        {
            PageViewsEnum.Home => new HomeViewModel(),
            PageViewsEnum.Ingredient => new IngredientViewModel(),
            PageViewsEnum.Supplier => new SupplierViewModel(),

            _ => throw new InvalidOperationException("Det fanns inte det du ville ha")
        };
    }

    public ViewModelBase LoadPageViewModel(PageViewsEnum pageEnum, string id)
    {
        return pageEnum switch
        {
            // PageViewsEnum.EditStudent => new EditStudentViewModel(new StudentService(), id)
            _ => throw new InvalidOperationException("Det fanns inte det du ville ha")
        };
    }
}
