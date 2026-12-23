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
using Core.Specifications;

namespace Client.ViewModels;

public partial class EditIngredientViewModel : ViewModelBase
{
    private readonly IGenericRepository<Ingredient> _repo;
    private readonly IGenericRepository<Supplier> _supplierRepo;

    private readonly MainWindowViewModel _mainWindow;
    private int _id;
    private Ingredient _ingredient = null!;

    [ObservableProperty]
    public partial IngredientListDto Ingredient { get; set; } = null!;

    [ObservableProperty]
    public partial SupplierListDto? SelectedSupplier { get; set; }

    [ObservableProperty]
    public partial string? CurrentSupplier { get; set; }

    [ObservableProperty]
    public partial bool EmptyMessage { get; set; } = false;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    public EditIngredientViewModel(IGenericRepository<Ingredient> repo, IGenericRepository<Supplier> repository, MainWindowViewModel mainWindowViewModel)
    {
        _repo = repo;
        _supplierRepo = repository;
        _mainWindow = mainWindowViewModel;
        PageTitle = "Uppdatera leverantör";
    }

    public async void Init(int id)
    {
        _id = id;
        await GetSupplier();
    }

    private async Task GetSupplier()
    {
        var entity = await _repo!.FindByIdAsync(_id);
        var entities = await _supplierRepo.ListAllAsync(new SupplierSpecification(null, null));

        if (entity is not null)
        {
            _ingredient = entity;
            var CurrentSup = entity.Supplier.MapTo();
            CurrentSupplier = $"Nuvarande leverantör {CurrentSup.SupplierName}";
            var ingredient = entity.MapTo();
            Ingredient = ingredient;
        }

        var suppliers = entities.Select(s => s.MapTo());
        Suppliers = new ObservableCollection<SupplierListDto>(suppliers.Where(x => x.SupplierName != "Saknas").DistinctBy(x => x.Id));

        if (Suppliers.Count <= 0)
        {
            EmptyMessage = true;
        }
    }

    [RelayCommand]
    private async Task Save()
    {
        try
        {
            if (Ingredient is not null && SelectedSupplier is not null)
            {
                _ingredient.IngredientName = Ingredient.IngredientName;
                _ingredient.ItemNumber = Ingredient.ItemNumber;
                _ingredient.KgPrice = Ingredient.KgPrice;

                var supplier = await _supplierRepo.FindByIdAsync(SelectedSupplier.Id);

                _ingredient.Supplier = supplier;

                await _repo.SaveAllAsync();
                _mainWindow.GoToIngredients();
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
