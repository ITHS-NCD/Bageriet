using Client.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IPageViewFactory _pageViewFactory;

    [ObservableProperty]
    public partial ViewModelBase CurrentView { get; set; } = new();

    public MainWindowViewModel(IPageViewFactory pageViewFactory)
    {
        _pageViewFactory = pageViewFactory;
        GoToHome();
    }

    [RelayCommand]
    public void GoToHome() => CurrentView = _pageViewFactory.LoadPageViewModel(Enums.PageViewsEnum.Home);

    [RelayCommand]
    public void GoToIngredients() => CurrentView = _pageViewFactory.LoadPageViewModel(Enums.PageViewsEnum.Ingredient);

    [RelayCommand]
    public void GoToSuppliers() => CurrentView = _pageViewFactory.LoadPageViewModel(Enums.PageViewsEnum.Supplier);


}