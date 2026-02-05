using UnityEngine;

namespace SSumStudy
{
	[CreateAssetMenu( fileName = "UnitData_", menuName = "Tile Game/Unit Data" )]
	public class CharacterData : ScriptableObject
	{
		[Header( "기본 정보" )]
		public string unitName;
		public GameObject modelPrefab;

		[Header( "전투 능력치" )]
		public int maxHp = 10;
		public int attackDice = 2; // 공격 주사위 개수
		public int defenseDice = 1; // 방어 주사위 개수
	}
}
