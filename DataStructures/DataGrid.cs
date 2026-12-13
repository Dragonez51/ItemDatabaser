using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input.Raw;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ItemDatabaser.DataStructures;

public partial class DataGrid : ObservableObject 
{
    // TODO: 
    //  1. Split elements generation in GenerateData() to different functions (example: GenerateInput(), GenerateDeleteButton(), etc.)
    //  2. After TODO#1, create a class of UserControl that will handle draw method.
    //  3. Think through how to redraw only an added row (rather than every single row) (same for added/deleted properties (columns)) 
    //  4. Think through how to get if a row is visible.

    // Maybe move it to a different place?
    [ObservableProperty] private static List<string> _types = new List<string>(){
        typeof(byte).Name,
        typeof(sbyte).Name,
        typeof(short).Name,
        typeof(ushort).Name,
        typeof(int).Name,
        typeof(uint).Name,
        typeof(long).Name,
        typeof(ulong).Name,
        typeof(char).Name,
        typeof(string).Name,
        typeof(bool).Name
    };
    
    [ObservableProperty] private Category? _loadedCategory;
    [ObservableProperty] private Grid? _mainGrid;
    private string? _selectedPropertyName; // previous property name while changing property name

    public DataGrid(Category category)
    {
        Load(category);
    }

    public void Load(Category category)
    {
        MainGrid = new Grid();
        MainGrid.Classes.Add("DataGrid");
        LoadedCategory = category;
        GenerateData();
    }

    public void Redraw()
    {
        MainGrid = new Grid();
        MainGrid.Classes.Add("DataGrid");
        GenerateColumnsAndHeaders();
        GenerateData();
    }

    private void GenerateColumnsAndHeaders()
    {
        if(LoadedCategory is null) return;
        if(MainGrid is null) return;
        
        MainGrid.ColumnDefinitions = new(){ new ColumnDefinition(GridLength.Auto) /* item name column*/ };

        Border border = new Border();
        border.Classes.Add("HeaderBorder");
        border[Grid.ColumnProperty] = 0;

        TextBlock ItemNameHeader = new TextBlock() { Text = "Name"};
        ItemNameHeader.Classes.Add("Header");
        
        border.Child = ItemNameHeader;
        MainGrid.Children.Add(border);

        foreach(var property in LoadedCategory.PropDefs)
        {
            MainGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto)); // properties columns
            
            border = new Border();
            border.Classes.Add("HeaderBorder");
            border[Grid.ColumnProperty] = property.Column;
            border.TabIndex = property.Column;

            StackPanel sp = new StackPanel(){ Orientation = Avalonia.Layout.Orientation.Vertical };
            sp.Classes.Add("HeaderStackPanel");

            Grid upperHeaderGrid = new Grid { ColumnDefinitions = new ColumnDefinitions{ new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Parse("20"))} };

            TextBox HeaderName = new TextBox(){ Text = property.Name };
            HeaderName.PlaceholderText = "Property name";
            HeaderName.AddHandler(TextBox.TextChangedEvent, HeaderBox_TextChanged);
            HeaderName.AddHandler(TextBox.GotFocusEvent, HeaderBox_GotFocus);
            HeaderName.Classes.Add("HeaderBox");
            HeaderName[Grid.ColumnProperty] = 0;

            var modButtonImg = new Image(){ Source = new Bitmap(AssetLoader.Open(new Uri("avares://ItemDatabaser/Assets/Img/ModButtonImg.png"))) };
            modButtonImg.Classes.Add("ButtonImage");
            modButtonImg.Width = 10;
            Button ModButton = new Button(){ Content = modButtonImg };
            ModButton.Width = 20;
            ModButton[Grid.ColumnProperty] = 1;

            var ModFlyout = new MenuFlyout();

            MenuItem Left = new MenuItem();
            Left.Header = "< Left";
            Left.Command = MovePropLeftCommand;
            Left.CommandParameter = property.Column;
            ModFlyout.Items.Add(Left);

            MenuItem Right = new MenuItem();
            Right.Header = "> Right";
            Right.Command = MovePropRightCommand;
            Right.CommandParameter = property.Column;
            ModFlyout.Items.Add(Right);

            MenuItem Separator = new MenuItem();
            Separator.Header = "-";
            ModFlyout.Items.Add(Separator);

            MenuItem DeleteProp = new MenuItem();
            DeleteProp.Icon = new Image(){ Source = new Bitmap(AssetLoader.Open(new Uri("avares://ItemDatabaser/Assets/Img/Trashcan.png"))) };
            DeleteProp.Header = "Delete";
            DeleteProp.Command = DeletePropCommand;
            DeleteProp.CommandParameter = property.Column;
            ModFlyout.Items.Add(DeleteProp);

            ModButton.Flyout = ModFlyout;

            upperHeaderGrid.Children.Add(HeaderName);
            upperHeaderGrid.Children.Add(ModButton);

            sp.Children.Add(upperHeaderGrid);

            ComboBox TypeBox = new ComboBox() { ItemsSource = Types };
            TypeBox.SelectedItem = property.ValueType;
            TypeBox.Name = Convert.ToString(property.PropertyID);
            TypeBox.AddHandler(ComboBox.SelectionChangedEvent, TypeBox_TypeChanged);
            TypeBox.Classes.Add("TypeBox");
            TypeBox.Classes.Add("Validate");

            sp.Children.Add(TypeBox);

            border.Child = sp;

            MainGrid.Children.Add(border);
        }

        MainGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto)); // delete item button / add property button column

        var addIcon = new Image(){ Source = new Bitmap(AssetLoader.Open(new Uri("avares://ItemDatabaser/Assets/Img/AddIcon.png"))) };
        addIcon.Classes.Add("ButtonImage");

        var AddPropButton = new Button(){ Content = addIcon };
        AddPropButton[Grid.ColumnProperty] = LoadedCategory.PropDefs.Count+1;
        AddPropButton.Command = AddPropCommand;
        AddPropButton.Classes.Add("Add");

        MainGrid.Children.Add(AddPropButton);
    }

    private void GenerateData()
    {
        _selectedPropertyName = null;

        if(LoadedCategory is null) return;
        if(MainGrid is null) return;

        MainGrid.Children.Clear();

        GenerateColumnsAndHeaders();

        MainGrid.RowDefinitions = new(){new RowDefinition(GridLength.Star)};

        int rowIndex = 1;
        foreach(var item in LoadedCategory.Items)
        {
            MainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));

            TextBox NameBox = new TextBox();
            NameBox.PlaceholderText = "Item name";
            NameBox.Bind(TextBox.TextProperty, new ReflectionBinding(nameof(item.Name))
            {
                Source = item,
                Mode = BindingMode.TwoWay 
            });
            NameBox[Grid.ColumnProperty] = 0;
            NameBox[Grid.RowProperty] = rowIndex;
            NameBox.Classes.Add("NameBox");
            NameBox.TabIndex = rowIndex*LoadedCategory.PropDefs.Count;

            MainGrid.Children.Add(NameBox);

            foreach(var property in item.PropValues)
            {
                TextBox ValueBox = new TextBox();
                ValueBox.Bind(TextBox.TextProperty, new ReflectionBinding(nameof(property.Value))
                {
                    Source = property,
                    Mode = BindingMode.TwoWay
                });
                if(property.PropertyDefinition is null) throw new Exception($"[DataGrid] GenerateData() => property.PropertyDefinition is null! [property: {property}]");
                ValueBox[Grid.ColumnProperty] = property.PropertyDefinition.Column;
                ValueBox[Grid.RowProperty] = rowIndex;
                ValueBox.DataContext = property;
                ValueBox.TabIndex = property.PropertyDefinition.Column+(rowIndex*LoadedCategory.PropDefs.Count);
                ValueBox.Classes.Add("ValueBox");
                ValueBox.Classes.Add("Validate");

                MainGrid.Children.Add(ValueBox); 
            }

            Button Delete = new Button();
            Delete[Grid.ColumnProperty] = LoadedCategory.PropDefs.Count+1;
            Delete[Grid.RowProperty] = rowIndex;
            Delete.Bind(Button.NameProperty, new ReflectionBinding(nameof(item.ItemID)){ Source = item });
            Delete.Command = DeleteItemCommand;
            Delete.CommandParameter = Delete.Name;
            Delete.TabIndex = rowIndex*LoadedCategory.PropDefs.Count + LoadedCategory.PropDefs.Count;

            var deleteImg = new Image(){ Source = new Bitmap(AssetLoader.Open(new Uri("avares://ItemDatabaser/Assets/Img/Trashcan.png"))) };
            deleteImg.Classes.Add("ButtonImage");
            
            Delete.Content = deleteImg;
            Delete.Classes.Add("Delete");

            MainGrid.Children.Add(Delete);

            rowIndex++;
        }
    }

    private void TypeBox_TypeChanged(object? sender, SelectionChangedEventArgs e)
    {
        if(LoadedCategory is null) return;

        var comboBox = sender as ComboBox;
        if(comboBox is null) throw new Exception("[DataGrid] TypeBox_TypeChanged() => comboBox is null!");
        if(comboBox.Name is null) throw new Exception("[DataGrid] TypeBox_TypeChanged() => comboBox.Name is null!");
        if(comboBox.SelectedItem is null) throw new Exception("[DataGrid] TypeBox_TypeChanged() => comboBox.SelectedItem is null!"); 

        var propID = Guid.Parse(comboBox.Name);

        LoadedCategory.SetType(propID, (string)comboBox.SelectedItem);
    }

    private void HeaderBox_TextChanged(object? sender, TextChangedEventArgs args)
    {
        if(LoadedCategory is null) return;

        var headerBox = sender as TextBox;
        if(headerBox is null) return;
        if(headerBox.Text is null) return;

        foreach(var prop in LoadedCategory.PropDefs)
        {
            if(!prop.Name.Equals(_selectedPropertyName)) continue;

            LoadedCategory.SetPropName(prop.PropertyID, headerBox.Text);
            prop.Name = headerBox.Text;
            _selectedPropertyName = headerBox.Text;
            break;
        }

    }

    private void HeaderBox_GotFocus(object? sender, EventArgs args)
    {
        _selectedPropertyName = (sender as TextBox)?.Text;
    }

    [RelayCommand] private void MovePropLeft(int index)
    {
        if(LoadedCategory is null) return;
        if(index == 1) return;
        LoadedCategory.MoveProp("Left", index);
        GenerateData();
    }

    [RelayCommand] private void MovePropRight(int index)
    {
        if(LoadedCategory is null) return;
        if(index == LoadedCategory.PropDefs.Count) return;
        LoadedCategory.MoveProp("Right", index);
        GenerateData();
    }

    [RelayCommand] private void DeleteProp(int index)
    {
        if(LoadedCategory is null) return;
        LoadedCategory.DeleteProperty(index);
        GenerateData();
    }

    [RelayCommand] public void AddProp()
    {
        if(LoadedCategory is null) return;
        LoadedCategory.AddPropDef();
        GenerateData();
    }

    public void AddItem()
    {
        LoadedCategory?.AddItem();
        GenerateData();
    }

    [RelayCommand] public void DeleteItem(string id)
    {
        if(LoadedCategory is null) return;

        foreach(var item in LoadedCategory.Items)
        {
            if(item.ItemID != Guid.Parse(id)) continue;

            LoadedCategory.Items.Remove(item);
            GenerateData();
            return;
        }
    }
}