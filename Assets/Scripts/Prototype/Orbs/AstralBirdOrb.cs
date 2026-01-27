using FishNet;
using FishNet.Object;
using Prototype.GlobalManagers;
using Prototype.Orbs.Spells;
using UnityEngine;

namespace Prototype.Orbs
{
	[CreateAssetMenu(fileName = "AstralBirdOrb", menuName = "Scriptable Objects/AstralBirdOrb")]
	public class AstralBirdOrb : OrbData, IDeflactableOrb
	{
		[SerializeField] private NetworkObject _prefab;
		public float SpawnHeight;
		public float SpawnDistance;
		public float TargetOffset;


		public override void Activate()
		{
			var mainPlayer = PlayerManager.Instance.MainPlayer;

			var direction = CameraManager.Instance.Camera.transform.forward;
			Player targetPlayer = null;

			var spawnPosHeightOffset = mainPlayer.transform.position + new Vector3(0f, SpawnHeight, 0f);
			if (PlayerManager.Instance.Focused)
			{
				var focusedPlayer = PlayerManager.Instance.FocusedPlayer;
				var focusedPosHeightOffset = focusedPlayer.transform.position + new Vector3(0f, TargetOffset, 0f);
				direction = focusedPosHeightOffset - spawnPosHeightOffset;
				targetPlayer = focusedPlayer;
			}

			direction = direction.normalized;

			var spawnPosition = spawnPosHeightOffset + (direction * SpawnDistance);
		
			var netObject = Instantiate(_prefab, spawnPosition, Quaternion.identity);
			InstanceFinder.ServerManager.Spawn(netObject, InstanceFinder.ClientManager.Connection);
			var fireballNetObject = netObject.GetComponent<AstralBirdNetObject>();
			fireballNetObject.InitAstralDarts(direction, targetPlayer?.transform, direction, new Vector3(0f, TargetOffset, 0f));
		}

		public void Activate(Transform target)
		{
			var mainPlayer = PlayerManager.Instance.MainPlayer;

			var spawnPosHeightOffset = mainPlayer.transform.position + new Vector3(0f, SpawnHeight, 0f);

			Debug.LogError(PlayerManager.Instance.FocusedPlayer);

			var focusedPosHeightOffset = target.position + new Vector3(0f, TargetOffset, 0f);
			var direction = focusedPosHeightOffset - spawnPosHeightOffset;

			direction = direction.normalized;

			var spawnPosition = spawnPosHeightOffset + (direction * SpawnDistance);

			var netObject = Instantiate(_prefab, spawnPosition, Quaternion.identity);
			InstanceFinder.ServerManager.Spawn(netObject, InstanceFinder.ClientManager.Connection);
			var fireballNetObject = netObject.GetComponent<AstralBirdNetObject>();
			fireballNetObject.InitAstralDarts(direction, target?.transform, direction, new Vector3(0f, TargetOffset, 0f));
		}
	}
}