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

public partial class AddIngredientViewModel : ViewModelBase
{
    private readonly IGenericRepository<Ingredient> _repo;
    private readonly IGenericRepository<Supplier> _repoSupplier;

    [ObservableProperty]
    public partial bool EmptyMessage { get; set; } = false;

    [ObservableProperty]
    public partial bool EmptyWarning { get; set; } = false;

    [ObservableProperty]
    public partial SupplierListDto SelectedSupplier { get; set; } = null!;

    [ObservableProperty]
    public partial string IngredientName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ItemNumber { get; set; } = string.Empty;

    [ObservableProperty]
    public partial decimal KgPrice { get; set; } = 0;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    public AddIngredientViewModel(IGenericRepository<Ingredient> repo, IGenericRepository<Supplier> repoSupplier)
    {
        _repo = repo;
        _repoSupplier = repoSupplier;
        Init();
    }

    private async void Init()
    {
        await LoadSuppliers();
    }

    private async Task LoadSuppliers()
    {
        try
        {
            var entities = await _repoSupplier.ListAllAsync(new SupplierSpecification(null, null));

            if (entities is not null)
            {
                var suppliers = entities.Select(s => s.MapTo());
                Suppliers = new ObservableCollection<SupplierListDto>(suppliers.Where(x => x.SupplierName != "Saknas").DistinctBy(x => x.Id));
            }

            if (!Suppliers.Any())
            {
                EmptyMessage = true;
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    [RelayCommand]
    private async Task Save()
    {
        try
        {
            if (SelectedSupplier is not null)
            {
                var id = SelectedSupplier.Id;
                var supplier = await _repoSupplier.FindByIdAsync(id);
                if (supplier is not null)
                {
                    Ingredient ingredient = new()
                    {
                        IngredientName = IngredientName,
                        ItemNumber = ItemNumber,
                        KgPrice = KgPrice,
                        Supplier = supplier
                    };

                    _repo.Add(ingredient);
                    await _repo.SaveAllAsync();

                    ClearData();
                }
                else
                {
                    EmptyWarning = true;
                }


            }

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    private void ClearData()
    {
        IngredientName = string.Empty;
        ItemNumber = string.Empty;
        KgPrice = 0;
    }

    [RelayCommand]
    private void Cancel()
    {
        EmptyWarning = false;
    }
}
