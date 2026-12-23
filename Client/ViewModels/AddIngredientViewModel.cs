using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls.Platform;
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

    // [ObservableProperty]
    // public partial IngredientListDto? Ingredient { get; set; }

    [ObservableProperty]
    public partial SupplierListDto? SelectedSupplier { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    [ObservableProperty]
    public partial string IngredientName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ItemNumber { get; set; } = string.Empty;

    [ObservableProperty]
    public partial int KgPrice { get; set; }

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
        var entities = await _repo!.ListAllAsync(new IngredientSpecification(null, null));

        if (entities is not null)
        {
            var suppliers = entities.Select(s => s.Supplier.MapTo());
            Suppliers = new ObservableCollection<SupplierListDto>(suppliers.DistinctBy(x => x.Id));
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


            }

        }
        catch (System.Exception)
        {

            throw;
        }

    }

    private void ClearData()
    {
        IngredientName = string.Empty;
        ItemNumber = string.Empty;
        KgPrice = 0;

    }
}
