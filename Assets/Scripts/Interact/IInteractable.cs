public interface IInteractable
{
    void Interact(Player player);
    string ObjectName { get; }
    bool ShouldOpenInventory => false; // 상호작용 시 인벤토리를 열어야 하는지. 필요한 경우에만 true로 설정

    // 추후에 필요하면 추가적인 메서드나 속성 추가
}