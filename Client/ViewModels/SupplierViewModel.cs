using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class SupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier>? _repo;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];


    public SupplierViewModel()
    {
        PageTitle = "Våra leverantörer";
    }

    public SupplierViewModel(IGenericRepository<Supplier> repo)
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
                // var entities = await _repo.ListAllAsync(new SupplierSpecification(null, null));
                // Suppliers = new ObservableCollection<SupplierListDto>(entities.Select(s => s.MapTo())).ToList();
            }
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }



}
