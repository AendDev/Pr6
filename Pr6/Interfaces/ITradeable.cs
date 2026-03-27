public interface ITradeable
{
    int Price { get; set; }
    void Sell();
    void Buy();
}
