using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using GameItemsWPF.Models;

public class GameItemViewModel : INotifyPropertyChanged
{
    private ObservableCollection<GameItem> _inventory;
    private GameItem? _selectedItem;

    public ObservableCollection<GameItem> Inventory
    {
        get => _inventory;
        set
        {
            _inventory = value;
            OnPropertyChanged();
        }
    }

    public GameItem? SelectedItem
    {
        get => _selectedItem;
        set
        {
            _selectedItem = value;
            OnPropertyChanged();
        }
    }

    public ICommand EquipCommand { get; }
    public ICommand UnequipCommand { get; }
    public ICommand SellCommand { get; }
    public ICommand BuyCommand { get; }
    public ICommand UpgradeCommand { get; }
    public ICommand ConsumeCommand { get; }
    public ICommand AddToStackCommand { get; }

    public GameItemViewModel()
    {
        Inventory = new ObservableCollection<GameItem>
        {
            new Sword("Меч Короля", "Легендарный меч древних королей", 25, 100),
            new HealthPotion("Малое зелье здоровья", "Восстанавливает 50 HP", 50, 10),
            new ProtectionRing("Кольцо Магии", "Кольцо, усиливающее защиту", 5, 20)
        };

        EquipCommand = new RelayCommand(Equip, () => SelectedItem is IEquippable);
        UnequipCommand = new RelayCommand(Unequip, () => SelectedItem is IEquippable);
        SellCommand = new RelayCommand(Sell, () => SelectedItem is ITradeable);
        BuyCommand = new RelayCommand(Buy, () => SelectedItem is ITradeable);
        UpgradeCommand = new RelayCommand(Upgrade, () => SelectedItem is IUpgradeable);
        ConsumeCommand = new RelayCommand(Consume, () => SelectedItem is IConsumable);
        AddToStackCommand = new RelayCommand(AddToStack, () => SelectedItem is IStackable);
    }

    private void Equip()
    {
        if (SelectedItem is IEquippable equippable)
            equippable.Equip();
    }

    private void Unequip()
    {
        if (SelectedItem is IEquippable equippable)
            equippable.Unequip();
    }

    private void Sell()
    {
        if (SelectedItem is ITradeable tradeable)
            tradeable.Sell();
    }

    private void Buy()
    {
        if (SelectedItem is ITradeable tradeable)
            tradeable.Buy();
    }

    private void Upgrade()
    {
        if (SelectedItem is IUpgradeable upgradeable)
            upgradeable.Upgrade();
    }

    private void Consume()
    {
        if (SelectedItem is IConsumable consumable)
            consumable.Consume();
    }

    private void AddToStack()
    {
        if (SelectedItem is IStackable stackable)
            stackable.AddToStack(1);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
