using FishNet;
using FishNet.Object;
using Prototype.GlobalManagers;
using Prototype.Orbs.Spells;
using UnityEngine;

namespace Prototype.Orbs
{
	[CreateAssetMenu(fileName = "FireBallOrb", menuName = "Scriptable Objects/FireBallOrb")]
	public class FireBallOrb : OrbData, IDeflactableOrb
	{
		[SerializeField] private NetworkObject _prefab;
		public float SpawnHeight;
		public float SpawnDistance;
		public float TargetOffset;


		public override void Activate()
		{
			var mainPlayer = PlayerManager.Instance.MainPlayer;

			var direction = CameraManager.Instance.Camera.transform.forward;

			var spawnPosHeightOffset = mainPlayer.transform.position + new Vector3(0f, SpawnHeight, 0f);
			if (PlayerManager.Instance.Focused)
			{
				//	Debug.LogError(PlayerManager.Instance.FocusedPlayer);
				var focusedPlayer = PlayerManager.Instance.FocusedPlayer;
				var focusedPosHeightOffset = focusedPlayer.transform.position + new Vector3(0f, TargetOffset, 0f);
				direction = focusedPosHeightOffset - spawnPosHeightOffset;
			}

			direction = direction.normalized;

			var spawnPosition = spawnPosHeightOffset + (direction * SpawnDistance);
		
			var netObject = Instantiate(_prefab, spawnPosition, Quaternion.identity);
			InstanceFinder.ServerManager.Spawn(netObject, InstanceFinder.ClientManager.Connection);
			var fireballNetObject = netObject.GetComponent<FireballSpellNetObject>();
			fireballNetObject.InitFireBall(direction);
		}

		public void Activate(Transform target)
		{
			var mainPlayer = PlayerManager.Instance.MainPlayer;

			var spawnPosHeightOffset = mainPlayer.transform.position + new Vector3(0f, SpawnHeight, 0f);


			var focusedPosHeightOffset = target.position + new Vector3(0f, TargetOffset, 0f);
			var direction = focusedPosHeightOffset - spawnPosHeightOffset;


			direction = direction.normalized;

			var spawnPosition = spawnPosHeightOffset + (direction * SpawnDistance);
			var netObject = Instantiate(_prefab, spawnPosition, Quaternion.identity);
			InstanceFinder.ServerManager.Spawn(netObject, InstanceFinder.ClientManager.Connection);
			var fireballNetObject = netObject.GetComponent<FireballSpellNetObject>();
			fireballNetObject.InitFireBall(direction);
		}
	}
}