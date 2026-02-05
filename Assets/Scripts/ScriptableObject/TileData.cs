using UnityEngine;

namespace SSumStudy
{
	public enum TileType
	{
		Grass,		// 0: 풀
		Water,		// 1: 물
		Stone,		// 2: 돌
		Sand,		// 3: 모래
		Lava,		// 4: 용암
	}

	[CreateAssetMenu( fileName = "TileData_", menuName = "Tile Game/Tile Data" )]
	public class TileData : ScriptableObject
	{
		[Header( "기본 정보" )]
		public TileType type;
		public string tileNameKey;
		public string tileDescKey;

		[Header("외형 및 설정")]
		public Material material;
		public bool isWalkable;
		public int movementCost = 1;
		public int damagePerTurn = 0;
	}
}
