using System;
using FishNet;
using FishNet.Object;
using Prototype.GlobalManagers;
using UnityEngine;

namespace Prototype.Orbs.Spells
{
	public class FireballSpellNetObject : NetworkBehaviour
	{
		public OrbData OrbData;
		private Vector3 _direction;
		[SerializeField] private float _projectileSpeed;
		[SerializeField] private float _maxTravelDistance;
		private float _currentDistance;
		private Vector3 _previousPosition;
		public float OrbRadius;
		private LayerMask _collisionDetectionMask;
		public int Damage;

		public void InitFireBall(Vector3 normalizedDirection)
		{
			_direction = normalizedDirection;
			_previousPosition = transform.position;
			_collisionDetectionMask = LayerMask.GetMask("Ground", "Player", "Shield", "TransparentShield");
		}

		// public void Start()
		// {
		// 	Debug.LogError($"Start FireBall: {Time.frameCount}");
		// }
		//
		// public void OnEnable()
		// {
		// 	Debug.LogError($"OnEnable FireBall: {Time.frameCount}");
		// }
		//
		// public void OnDisable()
		// {
		// 	Debug.LogError($"OnDisable FireBall: {Time.frameCount}");
		// }

		public void Update()
		{
			// if (!IsOwner)
			// {
			// 	Debug.LogError("not owner");
			// }

			if (Owner.IsLocalClient)
			{
				_previousPosition = transform.position;
				var moveVector = _direction * _projectileSpeed * Time.deltaTime;
				var frameDistance = moveVector.magnitude;
				_currentDistance += frameDistance;
				transform.position += moveVector;
				if (_maxTravelDistance < _currentDistance)
				{
					Despawn();
					return;
				}

				if (Physics.SphereCast(_previousPosition, OrbRadius, moveVector, out var hitInfo, frameDistance, _collisionDetectionMask))
				{
#if UNITY_EDITOR
					if (hitInfo.point == Vector3.zero)
					{
						Debug.LogError("freaking amazing unity");
					}
#endif

					if (hitInfo.transform.TryGetComponent<Player>(out var player))
					{
						player.MakeDamage(Damage);
						UIManager.Instance.ShowDamage(transform.position, Damage);
					}

					if (hitInfo.transform.TryGetComponent<DeflectShieldNetObject>(out var deflectShieldOrb))
					{
						deflectShieldOrb.Deflect(deflectShieldOrb.Owner, PlayerManager.Instance.MainPlayer, OrbData.name);
					}

					InstanceFinder.ServerManager.Despawn(this);
				}
			}
		}


		public void OnDrawGizmos()
		{
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(transform.position, OrbRadius);
			Gizmos.DrawWireSphere(transform.position, OrbRadius);
		}
	}
}