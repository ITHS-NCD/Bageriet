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

public partial class SupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier>? _repo;
    private int _supplierId;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; } = false;

    [ObservableProperty]
    public partial bool ShowAddress { get; set; } = false;

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SupplierName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    [ObservableProperty]
    public partial AddressListDto? Address { get; set; }


    public SupplierViewModel()
    {
        PageTitle = "Våra leverantörer";
    }

    public SupplierViewModel(IGenericRepository<Supplier> repo)
    {
        PageTitle = "Våra leverantörer";
        _repo = repo;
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
            if (_repo is not null)
            {
                var entities = await _repo.ListAllAsync(new SupplierSpecification(SearchValue, null));
                Suppliers = new ObservableCollection<SupplierListDto>(entities.Select(s => s.MapTo()).ToList());
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    [RelayCommand]
    public async Task Search()
    {
        await LoadSuppliers();
    }

    [RelayCommand]
    private async Task Delete(int id)
    {
        try
        {
            _supplierId = id;
            ShowDialog = true;
        }
        catch (Exception ex)
        {
            Console.Write(ex.Message);
        }
    }

    [RelayCommand]
    private async Task ShowAddresses(int id)
    {
        var entity = await _repo!.FindByIdAsync(id);
        if (entity is not null)
        {
            SupplierName = $"Adress för kund {entity.SupplierName}";
            Address = new()
            {
                Address = entity.Address.AddressLine,
                PostalCode = entity.Address.PostalCode.Code,
                City = entity.Address.PostalCode.City.Name
            };

        }
        ShowAddress = true;
    }

    [RelayCommand]
    private async Task Confirm()
    {
        ShowDialog = false;
        var supplier = await _repo!.FindByIdAsync(_supplierId);
        if (supplier is not null)
        {
            _repo!.Delete(supplier);
            await _repo!.SaveAllAsync();
            await LoadSuppliers();
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        ShowDialog = false;
        ShowAddress = false;
    }



}
