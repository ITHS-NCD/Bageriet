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

public partial class EditIngredientViewModel : ViewModelBase
{
    private readonly IGenericRepository<Ingredient> _repo;
    private int _id;

    [ObservableProperty]
    public partial IngredientListDto? Ingredient { get; set; }

    [ObservableProperty]
    public partial SupplierListDto? SelectedSupplier { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    public EditIngredientViewModel(IGenericRepository<Ingredient> repo)
    {
        _repo = repo;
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
        var entities = await _repo!.ListAllAsync(new IngredientSpecification(null, null));

        if (entity is not null)
        {
            var ingredient = entity.MapTo();
            Ingredient = ingredient;
        }

        var suppliers = entities.Select(s => s.Supplier!.MapTo());
        Suppliers = new ObservableCollection<SupplierListDto>(suppliers.DistinctBy(x => x.Id));
    }

    [RelayCommand]
    private async Task Save()
    {
        if (Ingredient is not null && SelectedSupplier is not null)
        {
            Ingredient ingredient = new()
            {
                Id = Ingredient.Id,
                IngredientName = Ingredient.IngredientName,
                ItemNumber = Ingredient.ItemNumber,
                KgPrice = Ingredient.KgPrice,
                Supplier = new()
                {
                    SupplierName = SelectedSupplier.SupplierName,
                    Address = new()
                    {
                        AddressLine = SelectedSupplier.Address,
                        PostalCode = new()
                        {
                            Code = SelectedSupplier.PostalCode,
                            City = new()
                            {
                                Name = SelectedSupplier.City
                            }
                        }
                    },
                    ContactPerson = new()
                    {
                        FirstName = SelectedSupplier.FirstName,
                        LastName = SelectedSupplier.LastName,
                        Email = SelectedSupplier.Email,
                        Phone = SelectedSupplier.Phone
                    }
                }

            };

            _repo.Update(ingredient);
            await _repo.SaveAllAsync();
        }
    }
}
