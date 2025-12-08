using UnityEngine;
using System.Collections.Generic;

public class MapGenerator : MonoBehaviour
{
    [Header("Map Settings")]
    public int mapRadius = 15;        // 맵 반지름 (너무 크면 렉 걸림, 15~20 추천)
    public float scale = 0.1f;        // 노이즈 스케일
    public int mapDepth = 5;          // 바닥 깊이 (얼마나 깊게 팔 수 있는지)
    
    [Header("Block Prefabs")]
    public GameObject dirtPrefab;     // 흙 블록
    public GameObject stonePrefab;    // 돌 블록 (깊은 곳)
    public GameObject grassPrefab;    // 잔디 블록 (맨 위)

    [Header("References")]
    public Transform playerTransform; // 맵 리셋 시 플레이어 위치 이동용

    // 생성된 블록들을 추적하기 위한 리스트
    private List<GameObject> activeVoxels = new List<GameObject>();
    private float seedX, seedZ;

    void Start()
    {
        RegenerateMap(); // 게임 시작 시 맵 생성
    }

    // 웨이브가 끝날 때마다 호출될 함수
    [ContextMenu("Generate New Map")]
    public void RegenerateMap()
    {
        // 1. 기존 맵 삭제
        ClearMap();

        // 2. 새로운 랜덤 시드 생성 (지형 패턴 변경)
        seedX = Random.Range(0f, 1000f);
        seedZ = Random.Range(0f, 1000f);

        // 3. 맵 생성
        GenerateVoxels();

        // 4. 플레이어 위치 초기화 (맵 중앙 상공으로)
        if (playerTransform != null)
        {
            playerTransform.position = new Vector3(0, 15, 0);
        }
    }

    void ClearMap()
    {
        foreach (var voxel in activeVoxels)
        {
            Destroy(voxel);
        }
        activeVoxels.Clear();
    }

    void GenerateVoxels()
    {
        // x, z: 평면 좌표
        for (int x = -mapRadius; x <= mapRadius; x++)
        {
            for (int z = -mapRadius; z <= mapRadius; z++)
            {
                // 원형 마스킹 (반지름 체크)
                if (x * x + z * z > mapRadius * mapRadius) continue;

                // 펄린 노이즈로 지표면 높이 계산
                float pX = (x + seedX) * scale;
                float pZ = (z + seedZ) * scale;
                int surfaceHeight = Mathf.FloorToInt(Mathf.PerlinNoise(pX, pZ) * 10); 

                // 바닥(Deep)부터 지표면(Surface)까지 블록 쌓기
                for (int y = -mapDepth; y <= surfaceHeight; y++)
                {
                    Vector3 pos = new Vector3(x, y, z);
                    GameObject prefabToUse = stonePrefab;
                    ResourceType typeToSet = ResourceType.Stone; // 기본값

                    // 블록 타입 결정 로직 (자원 시스템의 기초)
                    if (y == surfaceHeight) 
                    {
                        prefabToUse = grassPrefab; 
                        typeToSet = ResourceType.Grass; // 잔디 블록
                    }
                    else if (y > surfaceHeight - 3) 
                    {
                        prefabToUse = dirtPrefab; 
                        typeToSet = ResourceType.Dirt; // 흙 블록
                    }
                    else // 그 아래는 돌
                    {
                        // prefabToUse는 stonePrefab으로 유지
                        typeToSet = ResourceType.Stone; // 돌 블록
                    }
                    
                    // 블록 생성
                    GameObject voxel = Instantiate(prefabToUse, pos, Quaternion.identity, transform);
                    voxel.layer = LayerMask.NameToLayer("Ground"); 
                    activeVoxels.Add(voxel);
                    
                    // ⭐️ 중요: BlockData 컴포넌트 추가 및 자원 타입 설정
                    BlockData data = voxel.AddComponent<BlockData>();
                    data.resourceType = typeToSet;
                }
            }
        }
    }
}