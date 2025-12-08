using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    // 인벤토리를 딕셔너리로 관리 (자원 타입, 개수)
    private Dictionary<ResourceType, int> inventory = new Dictionary<ResourceType, int>();
    
    // 테스트용으로 인벤토리에 초기 자원을 넣어줍니다.
    void Start()
    {
        InitializeInventory();
    }

    void InitializeInventory()
    {
        // 모든 ResourceType을 0으로 초기화
        foreach (ResourceType type in System.Enum.GetValues(typeof(ResourceType)))
        {
            inventory.Add(type, 0);
        }
        
        // 테스트용 자원
        AddResource(ResourceType.Grass, 10);
        AddResource(ResourceType.Dirt, 20);
        AddResource(ResourceType.Stone, 15);
        
        Debug.Log("인벤토리 초기화 완료!");
    }

    // 자원 추가
    public void AddResource(ResourceType type, int amount)
    {
        if (inventory.ContainsKey(type))
        {
            inventory[type] += amount;
        }
        else
        {
            inventory.Add(type, amount);
        }
        Debug.Log($"자원 획득: {type} (+{amount}). 현재 {type}: {inventory[type]}");
    }

    // 자원 사용 (차감)
    public bool UseResource(ResourceType type, int amount)
    {
        if (inventory.ContainsKey(type) && inventory[type] >= amount)
        {
            inventory[type] -= amount;
            Debug.Log($"자원 사용: {type} (-{amount}). 남은 {type}: {inventory[type]}");
            return true;
        }
        
        Debug.LogWarning($"자원 부족! {type}가 {amount}개 필요하지만 {inventory[type]}개만 있습니다.");
        return false;
    }
    
    // 특정 자원의 개수를 확인
    public int GetResourceCount(ResourceType type)
    {
        return inventory.ContainsKey(type) ? inventory[type] : 0;
    }
}