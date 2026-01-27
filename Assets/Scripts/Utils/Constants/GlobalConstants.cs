using UnityEngine;

namespace Utils.Constants
{
	public static class GlobalConstants
	{
		public const float MAX_WORLD_SIZE = 256;
		public const float MIN_WORLD_SIZE = -256;
		public const float WORLD_SIZE = MAX_WORLD_SIZE - MIN_WORLD_SIZE;

		public static readonly Vector3 WORLD_OFFSET =
			new Vector3(WORLD_SIZE / 2f, WORLD_SIZE / 2f, WORLD_SIZE / 2f);

		//dropables store chunks data
		public const float DROPPABLE_STORE_CHUNK_SIZE = 2f;
		public const float DROPPABLES_STORE_CHUNKS_WIDTH_COUNT = WORLD_SIZE / DROPPABLE_STORE_CHUNK_SIZE;
		public const float DROPPABLES_STORE_CHUNKS_HEIGHT_COUNT = WORLD_SIZE / DROPPABLE_STORE_CHUNK_SIZE;
		public const float DROPPABLES_STORE_CHUNKS_DEPTH_COUNT = WORLD_SIZE / DROPPABLE_STORE_CHUNK_SIZE;


		public const float MAX_EMENY_SIZE = 30;
		public const float MIN_ENEMY_SIZE = 0;

		public const float DEFAULT_ENEMY_COLLIDER_HEIGHT = 2f;
		public const float DEFAULT_ENEMY_COLLIDER_RADIUS = DEFAULT_ENEMY_COLLIDER_HEIGHT / 4f;
		public const float ENEMY_CHECK_WALL_RAY_DISTANCE = DEFAULT_ENEMY_COLLIDER_RADIUS * 1.25f;

		public const ushort MAX_ENEMIES_COUNT = 1000;
	}
}