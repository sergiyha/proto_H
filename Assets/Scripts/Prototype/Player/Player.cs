using System;
using FishNet;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Transporting;
using PrimeTween;
using Prototype.GlobalManagers;
using UnityEngine;

// Inherit from NetworkBehaviour instead of MonoBehaviour
namespace Prototype
{
	public class Player : NetworkBehaviour
	{
		public CharacterController CharacterControlelr;
		private readonly SyncVar<int> _health = new SyncVar<int>(20);
		private readonly SyncVar<bool> _invincible = new SyncVar<bool>(false);
		public GameObject DeadView;
		public GameObject AliveView;
		public CharacterController CaraCharacterController;

		public int Health => _health.Value;

		private Tween _invisibilityTween;
		private Tween _delayInvincibilityReset;
		[SerializeField] private GameObject _visual;

		private int _accumulatedDamage;
		private float _accumulationTime = -1f;
		private float _maxAccumTime = 5;
		private float _maxAccumDamage = 5;

		


		[ServerRpc(RequireOwnership = false)]
		public void MakeDamage(int damage)
		{
			_accumulatedDamage += damage;
			if (_accumulationTime == -1f)
			{
				_accumulationTime = _maxAccumDamage;
			}

			if (_invincible.Value || _health.Value == 0) return;
			MakeDamageTarget(Owner);
			_health.Value -= damage;
			_health.Value = Mathf.Clamp(_health.Value, 0, 20);

			Debug.LogError("MakeDamage RPC");
		}

		[TargetRpc]
		private void MakeDamageTarget(NetworkConnection connection)
		{
			PlayerManager.Instance.OnDamageMade();
		}

		private void Update()
		{
			if (Health == 0)
			{
				_invisibilityTween.Stop();
				_delayInvincibilityReset.Stop();
				DeadView.gameObject.SetActive(true);
				AliveView.gameObject.SetActive(false);
				CaraCharacterController.enabled = false;
			}


			if (IsServerStarted)
			{
				if (_accumulationTime >= 0)
				{
					_accumulationTime -= Time.deltaTime;
					if (_accumulationTime <= 0)
					{
						_accumulationTime = -1;
						_accumulatedDamage = 0;
					}
				}

				if (_accumulatedDamage >= _maxAccumDamage)
				{
					SetInvincibility(true);
					_accumulatedDamage = 0;
					_accumulationTime = -1;
				}
			}
		}

		[ServerRpc(RequireOwnership = true, RunLocally = true)]
		private void SetInvincibility(bool invincibility)
		{
			_invincible.Value = invincibility;
		}


		private void OnInvincibleValueChange(bool prev, bool next, bool asserver)
		{
			if (asserver) return;
			_invisibilityTween.Stop();
			if (next)
			{
				Debug.LogError("invincible");

				_invisibilityTween = Tween.Custom(0f, 1f, 0.3f, (value) => { _visual.SetActive(value > 0.5f); }, Ease.Linear, -1, CycleMode.Yoyo);
			}
			else
			{
				Debug.LogError("vulnerable");
				_invisibilityTween.Stop();
				_visual.SetActive(true);
			}

			if (IsOwner && next)
			{
				_delayInvincibilityReset.Stop();
				_delayInvincibilityReset = Tween.Delay(6f, () => SetInvincibility(false));
			}
		}

		public override void OnDespawnServer(NetworkConnection connection)
		{
			Debug.LogError("Despawn");
			base.OnDespawnServer(connection);
		}


		public override void OnStartClient()
		{
			_invincible.OnChange += OnInvincibleValueChange;
			if (IsOwner)
			{
				PlayerManager.Instance.ProvidePlayer(this);
			}

			if (!IsOwner)
			{
				OtherPlayersManager.Instance.AddOtherPlayer(this);
			}
			
		}
		
		public override void OnStopClient()
		{
			_invincible.OnChange -= OnInvincibleValueChange;
			_invisibilityTween.Stop();
			_delayInvincibilityReset.Stop();
			if (!IsOwner)
			{
				OtherPlayersManager.Instance.RemoveOtherPlayer(this);
			}
		}
		
		
		public override void OnStopNetwork()
		{
			if (IsOwner)
			{
				OtherPlayersManager.Instance.RemoveOtherPlayer(this);
			}
		}


		
	}
}