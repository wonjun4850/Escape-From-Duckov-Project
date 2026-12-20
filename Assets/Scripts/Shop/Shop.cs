using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shop : MonoBehaviour, IInteractable, ISlotCollection
{
    #region 인터페이스 구현
    public void Interact(Player player)
    {
        throw new System.NotImplementedException();
    }

    public string ObjectName => throw new System.NotImplementedException();

    public int SlotCount => throw new System.NotImplementedException();

    public bool CanSetItem(int index, ItemInstance item)
    {
        throw new System.NotImplementedException();
    }

    public ItemInstance GetItem(int index)
    {
        throw new System.NotImplementedException();
    }

    public void SetItem(int index, ItemInstance item)
    {
        throw new System.NotImplementedException();
    }
    #endregion

    #region 내부 변수

    #endregion

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}