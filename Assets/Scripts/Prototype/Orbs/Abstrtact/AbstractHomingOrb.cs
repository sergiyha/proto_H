using FishNet;
using FishNet.Object;
using Prototype.GlobalManagers;
using Prototype.Orbs.Spells;
using UnityEngine;

namespace Prototype.Orbs
{
	public class AbstractHomingOrb : OrbData, IDeflactableOrb
	{
		[SerializeField] private NetworkObject _prefab;
		public float SpawnHeight;
		public float SpawnDistance;
		[SerializeField] private float[] ProjectileSpawnAngles;
		public bool OneDeflect;
		public float TargetOffset;

		public override void Activate()
		{
			var mainPlayer = PlayerManager.Instance.MainPlayer;

			var direction = CameraManager.Instance.Camera.transform.forward;

			var spawnPosHeightOffset = mainPlayer.transform.position + new Vector3(0f, SpawnHeight, 0f);

			Player target = null;
			if (PlayerManager.Instance.Focused)
			{
				target = PlayerManager.Instance.FocusedPlayer;
				var focusedPosHeightOffset = target.transform.position + new Vector3(0f, SpawnHeight, 0f);
				direction = focusedPosHeightOffset - spawnPosHeightOffset;
			}

			direction = direction.normalized;

			var spawnPosition = spawnPosHeightOffset + (direction * SpawnDistance);


			for (int i = 0; i < ProjectileSpawnAngles.Length; i++)
			{
				var netObject = Instantiate(_prefab, spawnPosition, Quaternion.identity);
				var startDirection = PerpendicularAround(direction, CameraManager.Instance.Camera.transform.up, ProjectileSpawnAngles[i]);
				InstanceFinder.ServerManager.Spawn(netObject, InstanceFinder.ClientManager.Connection);
				var fireballNetObject = netObject.GetComponent<AbstractHomingSpell>();
				fireballNetObject.InitAstralDarts(direction, target?.transform, startDirection, new Vector3(0f, TargetOffset, 0f));
			}
		}

		public static Vector3 PerpendicularAround(Vector3 direction, float angleDegrees)
		{
			if (direction == Vector3.zero)
				throw new System.ArgumentException("Direction cannot be zero.");

			Vector3 dir = direction.normalized;

			// Pick a vector not parallel to dir
			Vector3 arbitrary = Mathf.Abs(dir.z) < 0.99f ? Vector3.forward : Vector3.right;

			// First perpendicular vector
			Vector3 u = Vector3.Cross(dir, arbitrary).normalized;

			// Second perpendicular vector
			Vector3 w = Vector3.Cross(dir, u);

			// Rotate in the plane using angle
			float angleRad = angleDegrees * Mathf.Deg2Rad;
			return u * Mathf.Cos(angleRad) + w * Mathf.Sin(angleRad);
		}

		public static Vector3 PerpendicularAround(Vector3 direction, Vector3 objectUp, float angleDegrees)
		{
			if (direction == Vector3.zero)
				throw new System.ArgumentException("Direction cannot be zero.");

			Vector3 dir = direction.normalized;

			// Project objectUp onto the plane perpendicular to direction
			Vector3 u = (objectUp - Vector3.Dot(objectUp, dir) * dir).normalized;

			// If objectUp was parallel to direction, pick any perpendicular vector
			if (u == Vector3.zero)
			{
				Vector3 arbitrary = Mathf.Abs(dir.z) < 0.99f ? Vector3.forward : Vector3.right;
				u = Vector3.Cross(dir, arbitrary).normalized;
			}

			// Second perpendicular vector
			Vector3 w = Vector3.Cross(dir, u);

			// Rotate in the plane using angle
			float angleRad = angleDegrees * Mathf.Deg2Rad;
			return u * Mathf.Cos(angleRad) + w * Mathf.Sin(angleRad);
		}

		public void Activate(Transform target)
		{
			var mainPlayer = PlayerManager.Instance.MainPlayer;

			Vector3 direction;

			var spawnPosHeightOffset = mainPlayer.transform.position + new Vector3(0f, SpawnHeight, 0f);

			var focusedPosHeightOffset = target.transform.position + new Vector3(0f, SpawnHeight, 0f);
			direction = focusedPosHeightOffset - spawnPosHeightOffset;


			direction = direction.normalized;

			var spawnPosition = spawnPosHeightOffset + (direction * SpawnDistance);

			if (OneDeflect)
			{
				var randomProjectile = Random.Range(0, ProjectileSpawnAngles.Length);
				var netObject = Instantiate(_prefab, spawnPosition, Quaternion.identity);
				var startDirection = PerpendicularAround(direction, CameraManager.Instance.Camera.transform.up, ProjectileSpawnAngles[randomProjectile]);
				InstanceFinder.ServerManager.Spawn(netObject, InstanceFinder.ClientManager.Connection);
				var fireballNetObject = netObject.GetComponent<AbstractHomingSpell>();
				fireballNetObject.InitAstralDarts(direction, target?.transform, startDirection, new Vector3(0f, TargetOffset, 0f));
			}
			else
			{
				for (int i = 0; i < ProjectileSpawnAngles.Length; i++)
				{
					var netObject = Instantiate(_prefab, spawnPosition, Quaternion.identity);
					var startDirection = PerpendicularAround(direction, target.up, ProjectileSpawnAngles[i]);
					InstanceFinder.ServerManager.Spawn(netObject, InstanceFinder.ClientManager.Connection);
					var fireballNetObject = netObject.GetComponent<AbstractHomingSpell>();
					fireballNetObject.InitAstralDarts(direction, target, startDirection, new Vector3(0f, TargetOffset, 0f));
				}
			}
		}
	}
}