using UnityEngine;

public class BlockData : MonoBehaviour
{
    [Header("자원 설정")]
    public ResourceType resourceType; // 이 블록이 파괴될 때 얻을 자원 타입
    public int dropAmount = 1;       // 파괴 시 드랍될 자원 개수
    
    // (나중에) 체력이나 파괴 난이도 등을 추가할 수 있습니다.
}