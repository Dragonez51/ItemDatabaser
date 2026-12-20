using System;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using ItemDatabaser.DataStructures;

namespace ItemDatabaser.ViewModels;

public partial class InspectorViewModel : ViewModelBase
{
    [ObservableProperty] private bool _isTextVisible = true; // should "Select category" text be visible
    [ObservableProperty] private bool _isPropertiesVisible = false; // should data table be visible

    // public string CategoryName { get { if(Data is null) return "Data null!"; if(Data.LoadedCategory is null) return "LoadedCategory null!"; return Data.LoadedCategory.Name; } 
                                // set { if(Data is null) return; if(Data.LoadedCategory is null) return; Data.LoadedCategory.Name = value; } }

    [ObservableProperty] private DataGrid? _data; // table structure (mb rename)
    [ObservableProperty] private Grid? _dataGrid; // Avalonia object to link the visuals

    public void Load(Category category)
    {
        Data = new DataGrid(category);
        DataGrid = Data.MainGrid;
        ShowProperties();
    }

    public void Unload()
    {
        HideProperties();
    }

    public void AddItem()
    {
        Data?.AddItem();
    }

    private void ShowProperties()
    {
        IsTextVisible = false;
        IsPropertiesVisible = true;
    }

    private void HideProperties()
    {
        IsTextVisible = true;
        IsPropertiesVisible = false;
    }
}