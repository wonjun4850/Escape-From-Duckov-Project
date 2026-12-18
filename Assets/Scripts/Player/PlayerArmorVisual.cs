using UnityEngine;

public class PlayerArmorVisual : MonoBehaviour
{
    #region 인스펙터
    [Header("Helmet 생성 경로")]
    [SerializeField] private Transform _helmetRoot;
    [Header("Clothes 생성 경로")]
    [SerializeField] private Transform _clothesRoot;
    #endregion

    #region 내부 변수
    private Player _player;
    private GameObject _helmetObj;
    private GameObject _clothesObj;
    #endregion

    private void Awake()
    {
        _player = GetComponent<Player>();

        if (_player == null)
        {
            Debug.Log("플레이어 참조 실패");
        }
    }

    private void Start()
    {
        if (_player.EquipmentSlot != null)
        {
            _player.EquipmentSlot.OnSlotChanged += SlotChanged;
            SlotChanged((int)EquipmentSlot.EEquipmentSlotIndex.Head);
            SlotChanged((int)EquipmentSlot.EEquipmentSlotIndex.Body);
        }
    }

    private void OnDestroy()
    {
        if (_player.EquipmentSlot != null)
        {
            _player.EquipmentSlot.OnSlotChanged -= SlotChanged;
        }
    }

    private void SlotChanged(int index)
    {
        switch (index)
        {
            case (int)EquipmentSlot.EEquipmentSlotIndex.Head:
                UpdateHelmet(_player.EquipmentSlot.GetItem(index));
                break;

            case (int)EquipmentSlot.EEquipmentSlotIndex.Body:
                UpdateClothes(_player.EquipmentSlot.GetItem(index));
                break;
        }
    }
    
    private void UpdateHelmet(ItemInstance item)
    {
        if (_helmetObj != null)
        {
            Destroy(_helmetObj);
            _helmetObj = null;
        }

        if (item == null || item.ItemData.ItemPrefab == null)
        {
            return;
        }

        _helmetObj = Instantiate(item.ItemData.ItemPrefab, _helmetRoot);
    }

    private void UpdateClothes(ItemInstance item)
    {
        if (_clothesObj != null)
        {
            Destroy(_clothesObj);
            _clothesObj = null;
        }

        if (item == null || item.ItemData.ItemPrefab == null)
        {
            return;
        }

        _clothesObj = Instantiate(item.ItemData.ItemPrefab, _clothesRoot);
    }
}
