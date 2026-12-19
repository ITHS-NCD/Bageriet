using System.Threading.Tasks;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class EditSupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier> _repo;
    private int _id;

    [ObservableProperty]
    public partial DetailedSupplierDto? Supplier { get; set; }

    // [ObservableProperty]
    // public partial string FirstName { get; set; } = string.Empty;

    // [ObservableProperty]
    // public partial string LastName { get; set; } = string.Empty;

    // [ObservableProperty]
    // public partial string Email { get; set; } = string.Empty;

    // [ObservableProperty]
    // public partial string Phone { get; set; } = string.Empty;

    // [ObservableProperty]
    // public partial string AddressLine { get; set; } = string.Empty;

    // [ObservableProperty]
    // public partial string PostalCode { get; set; } = string.Empty;

    // [ObservableProperty]
    // public partial string City { get; set; } = string.Empty;

    // public EditSupplierViewModel()
    // {
    //     PageTitle = "Uppdatera leverantör";
    // }

    public EditSupplierViewModel(IGenericRepository<Supplier> repo)
    {
        _repo = repo;
        // _id = id;
        PageTitle = "Uppdatera leverantör";
        // Init();
    }

    public async void Init(int id)
    {
        _id = id;
        await GetSupplier();
    }

    private async Task GetSupplier()
    {
        var entity = await _repo.FindByIdAsync(_id);

        if (entity is not null)
        {
            Supplier = new DetailedSupplierDto()
            {
                Id = entity.Id,
                SupplierName = entity.SupplierName,
                FirstName = entity.ContactPerson.FirstName,
                LastName = entity.ContactPerson.LastName,
                Email = entity.ContactPerson.Email,
                Phone = entity.ContactPerson.Phone,
                Address = entity.Address.AddressLine,
                PostalCode = entity.Address.PostalCode.Code,
                City = entity.Address.PostalCode.City.Name
            };
        }
    }

    [RelayCommand]
    private async Task Save()
    {
        if (Supplier is not null)
        {
            Supplier supplier = new()
            {
                Id = Supplier.Id,
                SupplierName = Supplier.SupplierName,
                ContactPerson = new ContactPerson()
                {
                    FirstName = Supplier.FirstName,
                    LastName = Supplier.LastName,
                    Email = Supplier.Email,
                    Phone = Supplier.Phone
                },
                Address = new Address
                {
                    AddressLine = Supplier.Address,
                    PostalCode = new PostalCode()
                    {
                        Code = Supplier.PostalCode,
                        City = new City()
                        {
                            Name = Supplier.City
                        }
                    }
                }
            };

            _repo.Update(supplier);
            await _repo.SaveAllAsync();
        }
    }

}
