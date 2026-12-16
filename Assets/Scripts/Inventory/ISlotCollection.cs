
public interface ISlotCollection
{
    int SlotCount { get; }
    ItemInstance GetItem(int index);
    void SetItem(int index, ItemInstance item);
    bool CanSetItem(int index, ItemInstance item);
}