public interface IEquippable
{
    bool IsEquipped { get; set; }
    void Equip();
    void Unequip();
}
