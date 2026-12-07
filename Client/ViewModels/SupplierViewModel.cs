using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class SupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Core.Entities.Supplier>? _repo;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];


    public SupplierViewModel()
    {
        PageTitle = "Våra leverantörer";
    }

    public SupplierViewModel(IGenericRepository<Core.Entities.Supplier> repo)
    {
        PageTitle = "Våra leverantörer";
        _repo = repo;
    }

    private async Task LoadSuppliers()
    {
        try
        {
            if (_repo is not null)
            {
                var entities = await _repo.ListAsync();
                Suppliers = new ObservableCollection<SupplierListDto>(entities).ToList();
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }



}
