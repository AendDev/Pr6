using System.Windows;
using GameItemsWPF.Interfaces;

public class Sword : GameItem, IEquippable, ITradeable, IUpgradeable
{
    private int _damage;      // Урон меча
    private int _price;       // Цена меча
    private int _level;       // Уровень улучшения
    private bool _isEquipped; // Экипирован ли меч

    // Свойство Damage
    public int Damage
    {
        get => _damage;
        set
        {
            _damage = value;
            OnPropertyChanged();
        }
    }

    // Свойство Price
    public int Price
    {
        get => _price;
        set
        {
            _price = value;
            OnPropertyChanged();
        }
    }

    // Свойство Level
    public int Level
    {
        get => _level;
        set
        {
            _level = value;
            OnPropertyChanged();
        }
    }

    // Свойство IsEquipped
    public bool IsEquipped
    {
        get => _isEquipped;
        set
        {
            _isEquipped = value;
            OnPropertyChanged();
        }
    }

    public Sword(string name, string description, int damage, int price)
    {
        Name = name;
        Description = description;
        Damage = damage;
        Price = price;
        Level = 1;
    }

    public override string GetInfo()
    {
        return $"🗡 {Name} (Уровень {Level}, Урон: {Damage}, Цена: {Price} золотых)";
    }

    public void Equip()
    {
        IsEquipped = true;
        MessageBox.Show($"{Name} экипирован!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void Unequip()
    {
        IsEquipped = false;
        MessageBox.Show($"{Name} снят.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void Sell()
    {
        MessageBox.Show($"{Name} продан за {Price} золотых!", "Продажа", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void Buy()
    {
        MessageBox.Show($"{Name} куплен за {Price} золотых!", "Покупка", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void Upgrade()
    {
        Level++;
        Damage += 5;
        Price += 10;
        MessageBox.Show($"{Name} улучшен до уровня {Level}!", "Улучшение", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
