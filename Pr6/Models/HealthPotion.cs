using System.Windows;
using GameItemsWPF.Interfaces;

public class HealthPotion : GameItem, IConsumable, ITradeable, IStackable
{
    private int _healAmount;
    private int _price;
    private int _stackSize;

    public int HealAmount
    {
        get => _healAmount;
        set
        {
            _healAmount = value;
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

    public int StackSize
    {
        get => _stackSize;
        set
        {
            _stackSize = value;
            OnPropertyChanged();
        }
    }

    public HealthPotion(string name, string description, int healAmount, int price)
    {
        Name = name;
        Description = description;
        HealAmount = healAmount;
        Price = price;
        StackSize = 1;
    }

    public override string GetInfo()
    {
        return $"🍶 {Name} (Восстанавливает {HealAmount} HP, Кол-во: {StackSize}, Цена: {Price} золотых)";
    }

    public void Consume()
    {
        if (StackSize > 0)
        {
            StackSize--;
            MessageBox.Show($"Вы выпили {Name} и восстановили {HealAmount} HP!", "Использование", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        else
        {
            MessageBox.Show("Зелье закончилось!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    public void Sell()
    {
        MessageBox.Show($"{Name} продано за {Price} золотых!", "Продажа", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void Buy()
    {
        StackSize++;
        MessageBox.Show($"{Name} куплено! Теперь у вас {StackSize} шт.", "Покупка", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void AddToStack(int amount)
    {
        StackSize += amount;
        MessageBox.Show($"Добавлено {amount} {Name}. Теперь {StackSize} шт.", "Сложение", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
