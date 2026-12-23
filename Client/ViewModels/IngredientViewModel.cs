using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Client.DTOs;
using Client.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using Infrastructure.Configurations;

namespace Client.ViewModels;

public partial class IngredientViewModel : ViewModelBase
{
    private readonly IGenericRepository<Ingredient>? _repo;
    private int _ingredientId;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; } = false;

    [ObservableProperty]
    public partial string SearchValue { get; set; } = string.Empty;

    [ObservableProperty]
    public partial ObservableCollection<IngredientListDto> Ingredients { get; set; } = [];

    public IngredientViewModel()
    {
        PageTitle = "Ingredienser";
    }

    public IngredientViewModel(IGenericRepository<Ingredient> repo)
    {
        PageTitle = "Ingredienser";
        _repo = repo;
        Init();
    }

    private async void Init()
    {
        await LoadIngredients();
    }

    private async Task LoadIngredients()
    {
        if (_repo is not null)
        {
            try
            {
                var entities = await _repo.ListAllAsync(new IngredientSpecification(SearchValue, null));
                Ingredients = new ObservableCollection<IngredientListDto>(entities.Select(i => i.MapTo()).ToList());
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }

    [RelayCommand]
    public async Task Search()
    {
        await LoadIngredients();
    }

    [RelayCommand]
    private async Task Delete(int id)
    {
        try
        {
            _ingredientId = id;
            ShowDialog = true;
        }
        catch (Exception ex)
        {
            Console.Write(ex.Message);
        }
    }

    [RelayCommand]
    private async Task Confirm()
    {
        ShowDialog = false;
        var ingredient = await _repo!.FindByIdAsync(_ingredientId);
        if (ingredient is not null)
        {
            _repo!.Delete(ingredient);
            await _repo!.SaveAllAsync();
            await LoadIngredients();
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        ShowDialog = false;
    }
}
