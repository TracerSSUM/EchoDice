using System.Collections.Generic;
using UnityEngine;

namespace SSumStudy
{
	public class UnitManager : MonoBehaviour
	{
		// 어디서든 UnitManager.Instance로 부를 수 있게 함 (싱글톤 패턴)
		public static UnitManager Instance { get; private set; }

		[Header( "프리팹 연결" )] [SerializeField] private PlayerObject playerPrefab;
		[SerializeField] private EnemyObject enemyPrefab;

		// 현재 게임에 있는 모든 유닛 목록
		private List<UnitBase> _activeUnits = new List<UnitBase>();

		// [편의 기능] 현재 주인공(플레이어)를 기억해둠
		public UnitBase MainPlayer { get; private set; }

		private void Awake()
		{
			Instance = this;
		}

		// 유닛 소환 함수
		public void SpawnUnit( string type, TileObject startTile, CharacterData data )
		{
			UnitBase newUnit = null;

			if( type == "Player" )
			{
				newUnit = Instantiate( playerPrefab );
				MainPlayer = newUnit; // 주인공 등록
			}
			else if( type == "Enemy" )
			{
				newUnit = Instantiate( enemyPrefab );
			}

			if( newUnit != null )
			{
				newUnit.Initialize( startTile, data ); // 초기화
				_activeUnits.Add( newUnit ); // 명부에 등록
			}
		}

		// [핵심 기능] 특정 타일에 누가 서 있는지 확인 (전투 감지용)
		public UnitBase GetUnitAtTile( TileObject tile )
		{
			// 리스트를 뒤져서 해당 타일에 있는 유닛을 찾음
			return _activeUnits.Find( u => u.CurrentTile == tile );
		}
	}
}
