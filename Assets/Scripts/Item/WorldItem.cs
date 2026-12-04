using UnityEngine;
using UnityEngine.UI;

public class WorldItem : MonoBehaviour, IInteractable
{
    #region 인터페이스 구현
    public string ObjectName => _itemInstance != null ? _itemInstance.ItemData.ItemName : "";

    public void Interact(Player player)
    {
        if (player == null || player.Inventory == null || _itemInstance == null)
        {
            return;
        }

        if (player.Inventory.TryAddItem(_itemInstance))
        {
            Destroy(gameObject);
        }
    }
    #endregion

    #region 인스펙터
    [Header("아이템 이미지")]
    [SerializeField] private SpriteRenderer _itemImage;
    #endregion

    #region 내부 변수
    private ItemInstance _itemInstance;
    private Rigidbody _rb;
    #endregion

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();

        if (_rb == null)
        {
            Debug.LogError("WorldItem Rigidbody 컴포넌트가 없음");
        }
    }

    #region 외부 호출 함수
    public void Init(ItemInstance item)
    {
        if (item == null)
        {
            return;
        }

        _itemInstance = item;
        _itemImage.sprite = item.ItemData.ItemIcon;
    }

    public void Throw(Vector3 forward, float forwardForce, float upwardForce)
    {
        _rb.AddForce(forward * forwardForce + Vector3.up * upwardForce, ForceMode.Impulse);
    }
    #endregion
}
