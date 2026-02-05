using UnityEngine;

namespace SSumStudy
{
	public class GameManager : MonoBehaviour
	{
		[Header( "관리자들" )]
		[SerializeField] GridManager gridManager;
		[SerializeField] UnitManager unitManager; // 새로 만든 매니저 연결

		[Header( "데이터" )]
		[SerializeField] CharacterData playerData; // 플레이어 스탯
		[SerializeField] CharacterData enemyData; // 적 스탯

		// private void Start()
		// {
		// 	// 1. 맵 생성
		// 	gridManager.GenerateHexGrid();
		//
		// 	// 2. 유닛 소환 (하드코딩 대신 매니저에게 요청)
		// 	// (0,0) 위치에 플레이어 소환
		// 	TileObject startTile = gridManager.GetTileAt( new Vector2Int( 0, 0 ) );
		// 	unitManager.SpawnUnit( "Player", startTile, playerData );
		//
		// 	// (0,2) 위치에 적 소환 (테스트용)
		// 	TileObject enemyStartTile = gridManager.GetTileAt( new Vector2Int( 0, 2 ) );
		// 	if( enemyStartTile != null )
		// 	{
		// 		unitManager.SpawnUnit( "Enemy", enemyStartTile, enemyData );
		// 	}
		// }
		private void Start()
		{
			// 1. 맵 생성 (이제 리스트대로 만들어짐)
			gridManager.GenerateHexGrid();

			// 2. 유닛 소환
			// [변경] 무조건 (0,0)이 아니라, GridManager가 알려주는 '시작점' 사용
			TileObject startPoint = gridManager.StartTile;

			if( startPoint != null )
			{
				unitManager.SpawnUnit( "Player", startPoint, playerData );
			}
			else
			{
				Debug.LogError( "시작 타일이 없습니다! 맵 좌표 리스트를 확인하세요." );
			}

			// 적 소환 (테스트용: 끝점에 소환해보기)
			TileObject endPoint = gridManager.EndTile;
			if( endPoint != null )
			{
				unitManager.SpawnUnit( "Enemy", endPoint, enemyData );
			}
		}

		private void OnGUI()
		{
			// 1. 함수 시작 확인
			// Debug.Log("1. OnGUI 시작");

			// 2. 안전장치 (매니저 연결 체크)
			if( unitManager == null ) return;

			// 3. [의심 구간] 이동 중인지 체크
			// 만약 여기서 걸리면 버튼 그리는 코드로 못 내려갑니다.
			if( unitManager.MainPlayer != null && unitManager.MainPlayer.IsMoving )
			{
				// 범인을 잡았다! 이 로그가 뜨면 "이동 중" 판정이 계속 true인 상태입니다.
				GUI.color = Color.red;
				GUI.Label( new Rect( 20, 50, 300, 30 ), "🚫 플레이어가 이동 중이라 버튼 숨김!" );
				return;
			}

			// 4. [생존 확인] 여기까지 왔다면 무조건 버튼이 보여야 합니다.
			GUI.color = Color.white;
			GUI.Label( new Rect( 20, 80, 200, 20 ), "✅ 여기까지 코드 도착함!" );

			if( GUI.Button( new Rect( 20, 20, 150, 50 ), "주사위 굴리기! 🎲" ) )
			{
				DoPlayerTurn();
			}
		}

		private void DoPlayerTurn()
		{
			// 1. 주사위 굴림
			int dice = Random.Range( 1, 7 );
			Debug.Log( $"주사위 결과: {dice}" );

			// 2. 플레이어에게 이동 명령
			if( unitManager.MainPlayer != null )
			{
				StartCoroutine( unitManager.MainPlayer.Co_Move( dice ) );
			}
		}
	}
}
