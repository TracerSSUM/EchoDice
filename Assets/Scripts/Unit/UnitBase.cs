using System.Collections;
using UnityEngine;

namespace SSumStudy
{
	public abstract class UnitBase : MonoBehaviour
	{
		[Header( "유닛 설정" )]
		[SerializeField] protected CharacterData data;
		[SerializeField] protected float moveSpeed = 0.3f;
		[SerializeField] protected float yOffset = 0.5f;

		// 현재 내 위치 정보
		public TileObject CurrentTile { get; protected set; }

		// 지금 움직이는 중인가요? (중복 행동 방지)
		public bool IsMoving { get; protected set; }

		// 초기화 함수
		public virtual void Initialize( TileObject startTile, CharacterData unitData )
		{
			this.data = unitData;

			// 이름 변경 (디버깅용)
			gameObject.name = $"Unit_{unitData.unitName}";

			// 시작 위치로 순간이동
			TeleportTo( startTile );
		}

		// 순간이동 (강제 위치 지정)
		public void TeleportTo( TileObject targetTile )
		{
			if( targetTile == null ) return;

			CurrentTile = targetTile;

			// 시각적 위치 이동 (타일보다 살짝 위에)
			Vector3 targetPos = targetTile.transform.position;
			targetPos.y += yOffset;
			transform.position = targetPos;
		}

		// 주사위 굴려서 이동하는 코루틴 (GameManager에 있던 걸 여기로 이사시켰어요!)
		public IEnumerator Co_Move( int steps )
		{
			IsMoving = true;

			for( int i = 0; i < steps; i++ )
			{
				// 다음 갈 곳이 없으면 멈춤
				if( CurrentTile.nextTiles.Count == 0 ) break;

				// [중요] 나중엔 여기서 갈림길 선택 로직을 넣을 수 있습니다.
				// 지금은 무조건 첫 번째 길로 갑니다.
				TileObject nextTile = CurrentTile.nextTiles[0];

				TeleportTo( nextTile ); // 한 칸 이동

				yield return new WaitForSeconds( moveSpeed ); // 콩! 뛰는 시간
			}

			IsMoving = false;

			// 이동이 다 끝났으니, 도착한 곳에서 뭔가 해야겠죠?
			OnMoveFinished();
		}

		// "이동 끝났을 때 뭐 할래?" -> 자식(플레이어/적)마다 다르게 구현하도록 비워둡니다.
		protected abstract void OnMoveFinished();
	}
}
