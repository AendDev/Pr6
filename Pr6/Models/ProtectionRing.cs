using System.Windows;
using GameItemsWPF.Interfaces;

public class ProtectionRing : GameItem, IEquippable, ITradeable, IUpgradeable
{
    private int _defenseBonus;
    private int _price;
    private int _level;
    private bool _isEquipped;

    public int DefenseBonus
    {
        get => _defenseBonus;
        set
        {
            _defenseBonus = value;
            OnPropertyChanged();
        }
    }

    public int Price
    {
        get => _price;
        set
        {
            _price = value;
            OnPropertyChanged();
        }
    }

    public int Level
    {
        get => _level;
        set
        {
            _level = value;
            OnPropertyChanged();
        }
    }

    public bool IsEquipped
    {
        get => _isEquipped;
        set
        {
            _isEquipped = value;
            OnPropertyChanged();
        }
    }

    public ProtectionRing(string name, string description, int defenseBonus, int price)
    {
        Name = name;
        Description = description;
        DefenseBonus = defenseBonus;
        Price = price;
        Level = 1;
    }

    public override string GetInfo()
    {
        return $"💍 {Name} (Уровень {Level}, Защита: +{DefenseBonus}, Цена: {Price} золотых)";
    }

    public void Equip()
    {
        IsEquipped = true;
        MessageBox.Show($"{Name} надет!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void Unequip()
    {
        IsEquipped = false;
        MessageBox.Show($"{Name} снят.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void Sell()
    {
        MessageBox.Show($"{Name} продано за {Price} золотых!", "Продажа", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void Buy()
    {
        MessageBox.Show($"{Name} куплено за {Price} золотых!", "Покупка", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void Upgrade()
    {
        Level++;
        DefenseBonus += 2;
        Price += 15;
        MessageBox.Show($"{Name} улучшено до уровня {Level}!", "Улучшение", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
