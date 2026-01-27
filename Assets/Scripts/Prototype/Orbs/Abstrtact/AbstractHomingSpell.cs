using FishNet.Object;
using Prototype.GlobalManagers;
using UnityEngine;

namespace Prototype.Orbs
{
	public class AbstractHomingSpell : NetworkBehaviour
	{
		public OrbData OrbData;
		private Vector3 _startDirection;
		private Vector3 _direction;
		private Transform _target;
		public float _projectileSpeed;
		public float OrbRadius;
		public float ForwardTargetlesDistance;
		private Vector3 _tarGetLessTarget;
		private LayerMask _collisionDetectionMask;
		public int Damage;
		public float TurnRate;
		private Vector3 ArcDirection;
		private Vector3 _targetOffset;


		public void Start()
		{
			_collisionDetectionMask = LayerMask.GetMask("Ground", "Player", "Shield", "TransparentShield");
		}

		public void InitAstralDarts(Vector3 direction, Transform target, Vector3 startDirection, Vector3 targetOffset)
		{
			_targetOffset = targetOffset;
			_direction = direction;
			_startDirection = startDirection;
			if (target == null)
			{
				_tarGetLessTarget = transform.position + _direction * ForwardTargetlesDistance;
			}
			else
			{
				_target = target;
			}
		}

		private Vector3 _previousPosition;

		[SerializeField] private float _maxTravelDistance;

		private float _currentDistance;

		public void OnDrawGizmos()
		{
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(transform.position, OrbRadius);
		}

		public void Update()
		{
			if (Owner.IsLocalClient)
			{
				Debug.DrawLine(_previousPosition, transform.position, Color.cyan, 1000);
				float dt = Time.deltaTime;
				_previousPosition = transform.position;
				var toTarget = _target
					? (_target.transform.position + _targetOffset - transform.position).normalized
					: (_tarGetLessTarget - transform.position).normalized;

				_startDirection = Vector3.RotateTowards(_startDirection, toTarget, TurnRate * dt, 0f);

				// Move along current direction
				var velocity = _startDirection * _projectileSpeed * dt;
				transform.position += velocity;

				// Rotate projectile to face movement direction
				transform.forward = _startDirection;
				var frameDistance = velocity.magnitude;
				_currentDistance += frameDistance;


				if (_maxTravelDistance < _currentDistance)
				{
					Despawn();
					return;
				}

				if (Physics.SphereCast(_previousPosition, OrbRadius, velocity, out var hitInfo, frameDistance, _collisionDetectionMask))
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

					Despawn();
				}
			}
		}
	}
}