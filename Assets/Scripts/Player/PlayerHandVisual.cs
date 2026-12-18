using UnityEngine;

public class PlayerHandVisual : MonoBehaviour
{
    #region 인스펙터
    [Header("무기 루트")]
    [SerializeField] private GameObject _weaponLoot;
    [Header("아이템 루트, 스프라이트 교체")]
    [SerializeField] private GameObject _itemLoot;
    [SerializeField] private SpriteRenderer _itemSprite;
    #endregion

    #region 내부 변수
    private Player _player;
    #endregion

    private void Awake()
    {
        _player = GetComponent<Player>();

        if (_player == null)
        {
            Debug.Log("플레이어 참조 null");
        }
    }

    private void Start()
    {
        _player.Animation.OnHandDown += HandDown;
        HandDown(_player.Animation.HandSlotIndex);
    }

    private void OnDestroy()
    {
        if (_player != null && _player.Animation != null)
        {
            _player.Animation.OnHandDown -= HandDown;
        }
    }

    private void HandDown(int handSlotIndex)
    {
        bool isWeapon = handSlotIndex >= 0 && handSlotIndex < QuickSlotManager.WEAPON_SLOT_COUNT;
        bool isItem = handSlotIndex >= QuickSlotManager.WEAPON_SLOT_COUNT;

        _weaponLoot.SetActive(isWeapon);
        _itemLoot.SetActive(false);

        if (!isItem)
        {
            return;
        }

        int quickSlotIndex = handSlotIndex - QuickSlotManager.WEAPON_SLOT_COUNT;
        ItemInstance item = QuickSlotManager.Instance.QuickSlots[quickSlotIndex].ItemInstance;

        if (item == null)
        {
            return;
        }

        _itemSprite.sprite = item.ItemData.ItemIcon;
        _itemLoot.SetActive(true);
    }
}
