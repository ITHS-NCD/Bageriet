using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class EditSupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier> _repo;
    private readonly MainWindowViewModel _mainWindow;
    private int _id;
    private Supplier _editSupplier = null!;

    [ObservableProperty]
    public partial SupplierListDto? Supplier { get; set; }

    public EditSupplierViewModel(IGenericRepository<Supplier> repo, MainWindowViewModel mainWindowViewModel)
    {
        _repo = repo;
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
        var entity = await _repo.FindByIdAsync(_id);

        if (entity is not null)
        {
            _editSupplier = entity;
            var supplier = entity.MapTo();
            Supplier = supplier;
        }
    }

    [RelayCommand]
    private async Task Save()
    {
        if (Supplier is not null)
        {
            // Supplier supplier = new()
            // {
            //     Id = Supplier.Id,
            //     SupplierName = Supplier.SupplierName,
            //     ContactPerson = new ContactPerson
            //     {
            //         FirstName = Supplier.FirstName,
            //         LastName = Supplier.LastName,
            //         Email = Supplier.Email,
            //         Phone = Supplier.Phone
            //     },
            //     Address = new Address
            //     {
            //         AddressLine = Supplier.Address,
            //         PostalCode = new PostalCode
            //         {
            //             Code = Supplier.PostalCode,
            //             City = new City
            //             {
            //                 Name = Supplier.City
            //             }
            //         }
            //     }
            // };
            _editSupplier.Id = Supplier.Id;
            _editSupplier.SupplierName = Supplier.SupplierName;
            _editSupplier.ContactPerson.FirstName = Supplier.FirstName;
            _editSupplier.ContactPerson.LastName = Supplier.LastName;
            _editSupplier.ContactPerson.Email = Supplier.Email;
            _editSupplier.ContactPerson.Phone = Supplier.Phone;
            _editSupplier.Address.AddressLine = Supplier.Address;
            _editSupplier.Address.PostalCode.Code = Supplier.PostalCode;
            _editSupplier.Address.PostalCode.City.Name = Supplier.City;

            // _repo.Update(_editSupplier);
            await _repo.SaveAllAsync();

            _mainWindow.GoToSuppliers();
        }


    }
}
