using System.Collections.Generic;
using UnityEngine;

namespace SSumStudy
{
	public class GridManager : MonoBehaviour
	{
		[Header( "타일 설정" )]
		[SerializeField] TileObject tilePrefab;

		[Header( "맵 크기 (타일 간격)" )]
		[SerializeField] float hexSize = 1.0f;

		[Header( "타일 데이터 목록" )]
		[SerializeField] List<TileData> tileTypes;

		[Header( " [핵심] 맵 경로 데이터 " )] [Tooltip( "여기에 입력한 순서대로 길이 연결됩니다." )]
		[SerializeField] List<Vector2Int> mapPathCoordinates;

		public Dictionary<Vector2Int, TileObject> Tiles { get; private set; } =
			new Dictionary<Vector2Int, TileObject>();

		public TileObject StartTile { get; private set; }
		public TileObject EndTile { get; private set; }

		public void GenerateHexGrid()
		{
			// 1. 기존 청소
			foreach( Transform child in transform ) Destroy( child.gameObject );
			Tiles.Clear();
			StartTile = null;
			EndTile = null;

			if( mapPathCoordinates == null || mapPathCoordinates.Count == 0 )
			{
				Debug.LogError( "맵 경로 좌표가 비어있습니다! 인스펙터에서 좌표를 추가해주세요." );
				return;
			}

			TileObject previousTile = null; // 이전 타일을 기억할 변수

			// 2. 리스트에 적힌 순서대로 타일 생성
			for( int i = 0; i < mapPathCoordinates.Count; i++ )
			{
				Vector2Int coord = mapPathCoordinates[i];
				TileObject newTile = CreateTile( coord.x, coord.y );

				// 3. 이전 타일과 현재 타일 연결 (자동화)
				if( previousTile != null )
				{
					previousTile.SetNextTile( newTile );
					// 디버그 선 그리기 (씬 뷰에서 확인용)
					Debug.DrawLine( previousTile.transform.position, newTile.transform.position, Color.yellow, 100f );
				}

				// 4. 시작점과 도착점 지정
				if( i == 0 )
				{
					StartTile = newTile;
					newTile.name += "_START";
					// (옵션) 시작점 색깔 바꾸기 등
				}
				else if( i == mapPathCoordinates.Count - 1 )
				{
					EndTile = newTile;
					newTile.name += "_END";
					// (옵션) 도착점 색깔 바꾸기 등
				}

				previousTile = newTile; // 현재 타일을 다음 번을 위해 '이전 타일'로 등록
			}
		}
		private TileObject CreateTile( int q, int r )
		{
			// Hex 좌표를 3D 월드 좌표로 변환하는 공식 (기존 유지)
			float x = hexSize * ( Mathf.Sqrt( 3 ) * q + Mathf.Sqrt( 3 ) / 2.0f * r );
			float z = hexSize * ( 1.5f * r );
			Vector3 position = new Vector3( x, 0, z );

			TileObject newTile = Instantiate( tilePrefab, position, Quaternion.identity );
			newTile.transform.SetParent( this.transform );

			// 모양 교정
			newTile.transform.localRotation = Quaternion.Euler( 0, 30, 0 );
			newTile.transform.localScale = new Vector3( hexSize * 2.0f, 0.2f, hexSize * 2.0f );

			// 랜덤 데이터 주입 (나중에는 리스트에서 지정 가능)
			TileData randomData = tileTypes[Random.Range( 0, tileTypes.Count )];
			newTile.Init( randomData, q, r );

			// 딕셔너리에 등록
			Tiles.Add( new Vector2Int( q, r ), newTile );

			return newTile;
		}

		public TileObject GetTileAt( Vector2Int coord )
		{
			if( Tiles.TryGetValue( coord, out TileObject tile ) ) return tile;
			return null;
		}
	}
}
