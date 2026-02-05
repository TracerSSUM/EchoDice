using System.Collections.Generic;
using UnityEngine;

namespace SSumStudy
{
	public class TileObject : MonoBehaviour
	{
		private Renderer _renderer;

		// 타일이 가지고 있는 자신의 데이터 (읽기 전용)
		public TileData Data { get; private set; }

		// 좌표 정보
		public Vector2Int Coordinate { get; private set; }

		[Header( "보드게임 경로 설정" )]
		// 내 다음에 갈 타일 (갈림길이 있을 수 있으니 리스트로 관리)
		public List<TileObject> nextTiles = new List<TileObject>();

		private void Awake()
		{
			_renderer = GetComponent<Renderer>();
		}

		// 초기화 함수: 좌표와 데이터를 한 번에 받습니다.
		public void Init( TileData data, int q, int r )
		{
			this.Data = data;
			this.Coordinate = new Vector2Int( q, r );

			if( _renderer != null && data.material != null )
			{
				_renderer.material = data.material;
			}

			// 이름도 보기 좋게 변경 (디버깅용)
			gameObject.name = $"Hex_{data.type}_{q}_{r}";
		}

		// [기능 추가] 다음 타일을 연결해주는 함수 (관리자가 쓸 예정)
		public void SetNextTile( TileObject tile )
		{
			if( !nextTiles.Contains( tile ) )
			{
				nextTiles.Add( tile );
			}
		}
	}
}
