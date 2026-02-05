using UnityEngine;

namespace SSumStudy
{
	public class PlayerObject : UnitBase
	{
		protected override void OnMoveFinished()
		{
			Debug.Log($"[플레이어] {CurrentTile.name}에 도착했습니다! 이벤트가 있나요?");

			// 예: 여기에 아이템 획득이나 타일 이벤트 체크 로직 추가
		}
	}
}
