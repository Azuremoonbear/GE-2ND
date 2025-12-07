using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Settings")]
    public float interactDistance = 5f; // 블록을 캘 수 있는 최대 거리
    public LayerMask groundLayer;       // 블록 레이어 (Ground)

    [Header("Building")]
    public GameObject blockToPlace;     // 설치할 블록 프리팹 (임시)

    private Camera playerCamera;
    // 인벤토리 관리자 참조
    private InventoryManager inventoryManager;
    // 설치할 블록의 자원 타입을 임시로 지정
    public ResourceType blockTypeToPlace = ResourceType.Stone;
    // 설치 시 필요한 자원 개수
    public int buildCost = 1;

    void Start()
    {
        playerCamera = Camera.main; // 메인 카메라 가져오기

        // InventoryManager 찾아서 연결
        inventoryManager = FindObjectOfType<InventoryManager>(); 
        if (inventoryManager == null) 
        {
            Debug.LogError("InventoryManager를 찾을 수 없습니다! GameManager 오브젝트에 연결했는지 확인하세요.");
        }
    }

    void Update()
    {
        // 1. 좌클릭: 블록 파괴
        if (Input.GetMouseButtonDown(0)) 
        {
            TryDestroyBlock();
        }

        // 2. 우클릭: 블록 설치
        if (Input.GetMouseButtonDown(1))
        {
            TryPlaceBlock();
        }
    }

    void TryDestroyBlock()
    {
        // 화면 정중앙(0.5, 0.5)에서 레이저 발사
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance, groundLayer))
        {
            BlockData blockData = hit.collider.gameObject.GetComponent<BlockData>();
            if (blockData != null)
            {
                // 자원 획득 로직
                inventoryManager.AddResource(blockData.resourceType, blockData.dropAmount);
                
                // 블록 파괴
                Destroy(hit.collider.gameObject);
            }
            else
            {
                Debug.LogWarning("파괴하려는 블록에 BlockData 컴포넌트가 없습니다.");
            }
        }
    }

    void TryPlaceBlock()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        // 1. 먼저 레이저를 쏴서 설치할 땅이 있는지 확인
        if (Physics.Raycast(ray, out hit, interactDistance, groundLayer))
        {
            // 설치할 위치 계산 (클릭한 면의 바로 옆)
            Vector3 placePos = hit.transform.position + hit.normal;

            // 2. 플레이어의 위치와 너무 겹치지 않는지 확인 (끼임 방지)
            if (Vector3.Distance(transform.position, placePos) > 1.5f)
            {
                // 3. ⭐️ 가장 중요: 자원이 있는지 확인하고, 있으면 소모! (성공 시 true 반환)
                if (inventoryManager.UseResource(blockTypeToPlace, buildCost))
                {
                    // 자원 차감에 성공했으니 실제로 블록 생성
                    GameObject newBlock = Instantiate(blockToPlace, placePos, Quaternion.identity);
                    newBlock.layer = LayerMask.NameToLayer("Ground");
                    newBlock.transform.parent = hit.transform.parent;

                    // 생성된 블록에도 데이터를 줘서 나중에 다시 캘 수 있게 함
                    BlockData data = newBlock.AddComponent<BlockData>();
                    data.resourceType = blockTypeToPlace;
                    data.dropAmount = 1;

                    // (선택사항) 로그 확인
                    // Debug.Log("블록 설치 성공!");
                }
                else
                {
                    Debug.LogWarning($"자원 부족! {blockTypeToPlace}가 부족하여 설치할 수 없습니다.");
                }
            }
            else
            {
                Debug.LogWarning("플레이어와 너무 가까워서 설치할 수 없습니다.");
            }
        }
    }
}