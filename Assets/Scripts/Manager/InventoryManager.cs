using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    // 所持しているアイテムと個数のペアクラス
    [System.Serializable]
    public class InventoryEntry
    {
        public ItemData item;
        public int count;
    }

    [SerializeField] private List<InventoryEntry> inventoryList = new List<InventoryEntry>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // シーン遷移しても削除しない
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 所持リストを取得する
    /// </summary>
    public List<InventoryEntry> GetInventoryList()
    {
        return inventoryList;
    }

    /// <summary>
    /// アイテムを指定個数追加する
    /// </summary>
    public void AddItem(ItemData item, int amount = 1)
    {
        if (item == null) return;

        // 既存のリスト内に同じアイテムがあるか検索
        InventoryEntry entry = inventoryList.Find(x => x.item == item);
        if (entry != null)
        {
            entry.count += amount;
        }
        else
        {
            inventoryList.Add(new InventoryEntry { item = item, count = amount });
        }
    }

    /// <summary>
    /// アイテムを消費する（0個になったらリストから削除）
    /// </summary>
    public bool ConsumeItem(ItemData item, int amount = 1)
    {
        InventoryEntry entry = inventoryList.Find(x => x.item == item);
        if (entry != null && entry.count >= amount)
        {
            entry.count -= amount;
            if (entry.count <= 0)
            {
                inventoryList.Remove(entry);
            }
            return true;
        }
        return false; // 所持数が足りない
    }

    /// <summary>
    /// アイテムを減らす・削除する（ConsumeItemと同じ処理）
    /// </summary>
    public bool RemoveItem(ItemData item, int amount = 1)
    {
        return ConsumeItem(item, amount);
    }

    /// <summary>
    /// 指定したアイテムの所持数を取得する
    /// </summary>
    public int GetItemCount(ItemData item)
    {
        InventoryEntry entry = inventoryList.Find(x => x.item == item);
        return entry != null ? entry.count : 0;
    }
}