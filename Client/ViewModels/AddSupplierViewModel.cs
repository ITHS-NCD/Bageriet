using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class AddSupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier> _repo;

    [ObservableProperty]
    public partial string SupplierName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string FirstName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string LastName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Phone { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string AddressLine { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string PostalCode { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string City { get; set; } = string.Empty;

    public AddSupplierViewModel(IGenericRepository<Supplier> repo)
    {
        _repo = repo;
    }

    [RelayCommand]
    private async Task Save()
    {
        try
        {
            Supplier supplier = new()
            {
                SupplierName = SupplierName,
                ContactPerson = new ContactPerson()
                {
                    FirstName = FirstName,
                    LastName = LastName,
                    Email = Email,
                    Phone = Phone
                },
                Address = new Address()
                {
                    AddressLine = AddressLine,
                    PostalCode = new PostalCode()
                    {
                        Code = PostalCode,
                        City = new City()
                        {
                            Name = City
                        }
                    }
                }
            };

            _repo.Add(supplier);
            await _repo.SaveAllAsync();

            ClearData();

        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    private void ClearData()
    {
        SupplierName = string.Empty;
        FirstName = string.Empty;
        LastName = string.Empty;
        Email = string.Empty;
        Phone = string.Empty;
        AddressLine = string.Empty;
        PostalCode = string.Empty;
        City = string.Empty;
    }
}
