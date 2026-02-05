using UnityEngine;

namespace SSumStudy
{
	public class EnemyObject : UnitBase
	{
		// 이동이 끝났을 때 적이 할 일
		protected override void OnMoveFinished()
		{
			Debug.Log( $"[적] 크하하! {CurrentTile.name}에 도착했다. 공격 준비!" );

			// 예: 주변에 플레이어가 있으면 공격
		}
	}
}
