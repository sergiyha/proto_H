using System;
using System.Collections.Generic;
using System.Threading;
using FishNet;
using FishNet.Transporting;
using GameKit.Dependencies.Utilities;
using PrimeTween;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;
using Utils;

namespace Prototype.GlobalManagers
{
	public class PlayerManager : MonoSceneManager<PlayerManager>
	{
		//public OrbData BaseOrb;
		//public OrbData TestOrb;
		public OrbPlace CurrentDetectedOrb;
		private int _maxMP;
		private int _currentMP;
		public float ManaRegenTime;
		private bool _isCasting;
		private int _currentPlayerId;
		public List<OrbCountInDeck> OrbDeck;
		//public PlayerSpawnerNetBehaviour _spawnerbehaviour;

		private Tween _regenManaTween;
		private Player _ownedPlayer;
		public Player MainPlayer => _ownedPlayer;
		private InputAction action1;
		private InputAction action2;
		private InputAction action3;
		private InputAction action4;
		private InputAction MoveAction;
		private InputAction LookAround;
		private InputAction TargetFocusAction;
		private InputAction NextRightFocus;
		private InputAction NextLeftFocus;
		private InputAction JumpAction;

		private OrbSpell[] _orbsSpells = new OrbSpell[4];
		private bool _nearOrb;

		public event Action<int, int> OnManaChanged;
		public event Action<int> OnRemoveSpell;
		public event Action<int, OrbData> OnAddSpell;
		public event Action<int, int> OnCastSpell;
		public int SpellsCount = 30;


		private void StopConnection(ClientConnectionStateArgs state)
		{
			if (state.ConnectionState == LocalConnectionState.Stopping)
			{
				_cts.Cancel();
			}
		}


		public void Start()
		{
			InstanceFinder.ClientManager.OnClientConnectionState += StopConnection;

			_groundCheckLayer = LayerMask.GetMask("Ground");
			for (int i = 0; i < _orbsSpells.Length; i++)
			{
				TyGetNextOrb(out var orb);
				_orbsSpells[i] = new OrbSpell(orb);
				AddSlot(i, orb);
			}

			//_orbsSpells[1].SetSpell(TestOrb);
			//AddSlot(1, TestOrb);

			_regenManaTween = Tween.Delay(ManaRegenTime, RegenMana);
			_cts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
			BindActions();
		}

		public void OnDisable()
		{
			if (InstanceFinder.ClientManager)
				InstanceFinder.ClientManager.OnClientConnectionState -= StopConnection;
		}

		public override void OnDestroy()
		{
			OnManaChanged = null;
			OnRemoveSpell = null;
			OnAddSpell = null;
			OnCastSpell = null;
			_regenManaTween.Stop();
			base.OnDestroy();
		}

		private void Update()
		{
			if (_ownedPlayer == null) return;
			if (_ownedPlayer.Health <= 0)
			{
				StopFocusing();
			}

			if (_ownedPlayer.Health > 0)
			{
				CheckOrbAppearance();
				UseOrbAction();
				CheckCameraFocus();
				CheckNextCameraFocus();
				JumpAndGravity();
			}

			MoveCameraUnfocused();
			if (_ownedPlayer.Health > 0)
			{
				MovePlayer();
				MoveCameraFocused();
			}
		}


		private Tween _focusingTweeen;
		public bool Focused { get; private set; }
		private Player _focusedTarget;
		public Player FocusedPlayer => _focusedTarget;

		private void CheckNextCameraFocus()
		{
			if (!Focused) return;
			if (NextRightFocus.WasPressedThisFrame())
			{
				RefocusingTween(true);
			}

			if (NextLeftFocus.WasPressedThisFrame())
			{
				RefocusingTween(false);
			}
		}

		private void MoveCameraFocused()
		{
			if (!Focused) return;
			if (!_focusingTweeen.isAlive)
				CameraManager.Instance.CameraFollower.forward = _focusedTarget.transform.position - CameraManager.Instance.CameraFollower.position;

			_cameraRotationY = NormalizeAngle(CameraManager.Instance.CameraFollower.rotation.eulerAngles.y);
			_cameraRotationX = NormalizeAngle(CameraManager.Instance.CameraFollower.rotation.eulerAngles.x);
		}

		private void CheckCameraFocus()
		{
			if (!TargetFocusAction.WasPressedThisFrame()) return;

			if (!Focused && !_focusingTweeen.isAlive)
			{
				StartFocusing();
			}
			else if (Focused)
			{
				StopFocusing();
			}
		}

		private void RefocusingTween(bool right)
		{
			_focusingTweeen.Stop();
			if (!OtherPlayersManager.Instance.TryGetNext(right, _focusedTarget, _ownedPlayer, out _focusedTarget)) return;
			//Debug.LogError("Focus");
			var currentRotation = CameraManager.Instance.CameraFollower.rotation;
			_focusingTweeen = Tween.Custom(0f, 1f, 0.2f, (value) =>
			{
				var futureRotation = Quaternion.LookRotation(_focusedTarget.transform.position - CameraManager.Instance.CameraFollower.position);
				CameraManager.Instance.CameraFollower.rotation = Quaternion.Slerp(currentRotation, futureRotation, value);
			});
		}

		private void StopFocusing()
		{
			if (!Focused) return;
			_focusingTweeen.Stop();
			Focused = false;
			_focusingTweeen = Tween.Custom(0f, 1f, 0.2f, (value) =>
			{
				var currentActualLocalRotation = CameraManager.Instance.ActualCameraFollower.localRotation;
				CameraManager.Instance.ActualCameraFollower.localRotation = Quaternion.Slerp(currentActualLocalRotation, Quaternion.identity, value);
			});
		}

		private void StartFocusing()
		{
			_focusingTweeen.Stop();
			var currentRotation = CameraManager.Instance.CameraFollower.rotation;
			var currentActualLocalRotation = CameraManager.Instance.ActualCameraFollower.localRotation;
			if (!OtherPlayersManager.Instance.TryGetPlayerToFocus(_ownedPlayer, out _focusedTarget)) return;
			Focused = true;
			_focusingTweeen = Tween.Custom(0f, 1f, 0.2f, (value) =>
			{
				var futureRotation = Quaternion.LookRotation(_focusedTarget.transform.position - CameraManager.Instance.CameraFollower.position);
				CameraManager.Instance.CameraFollower.rotation = Quaternion.Slerp(currentRotation, futureRotation, value);
				CameraManager.Instance.ActualCameraFollower.localRotation =
					Quaternion.Slerp(currentActualLocalRotation, Quaternion.Euler(15, 0, 0), value);
			});
		}

		private void FixedUpdate()
		{
			if (_ownedPlayer == null) return;
			CheckGround();
		}

		[BoxGroup("Movement")] public float InertiaChangeRate;
		[BoxGroup("Movement")] public float FlyInertiaChangeRate;
		[BoxGroup("Movement")] public float MovementSpeed = 14;
		private Vector3 _previousMoveDirection;


		[BoxGroup("Camera")] [SerializeField] private Vector2 CameraRotationSpeed;
		[BoxGroup("Camera")] [SerializeField] private CommonStructs.MaxMinValue VerticalEggeCameraAngles;
		[BoxGroup("Camera")] [SerializeField] private Vector3 CameraFollowerOffsetPosition;

		private float _cameraRotationY;
		private float _cameraRotationX;


		private void MoveCameraUnfocused()
		{
			if (!Focused)
			{
				var mouseInput = LookAround.ReadValue<Vector2>();
				var mouseInputSqrMagnitude = new Vector3(mouseInput.x, mouseInput.y).sqrMagnitude;

				if (mouseInputSqrMagnitude >= 0.0001f)
				{
					_cameraRotationY += mouseInput.x * CameraRotationSpeed.x;
					_cameraRotationX += -mouseInput.y * CameraRotationSpeed.y;

					// clamp our rotations so our values are limited 360 degrees
					_cameraRotationY = ClampAngle(_cameraRotationY, float.MinValue, float.MaxValue);
					_cameraRotationX = ClampAngle(
						_cameraRotationX,
						VerticalEggeCameraAngles.Min,
						VerticalEggeCameraAngles.Max);

					// Cinemachine will follow this target
					CameraManager.Instance.CameraFollower.transform.rotation = Quaternion.Euler(_cameraRotationX, _cameraRotationY, 0.0f);
				}
			}
		}

		private static float ClampAngle(float lfAngle, float lfMin, float lfMax)
		{
			if (lfAngle < -360f) lfAngle += 360f;
			if (lfAngle > 360f) lfAngle -= 360f;
			return Mathf.Clamp(lfAngle, lfMin, lfMax);
		}

		private static float NormalizeAngle(float angle)
		{
			if (angle > 180f)
				angle -= 360f;
			return angle;
		}

		private void MovePlayer()
		{
			if (_blockMotion)
			{
				_previousMoveDirection = Vector3.zero;

				return;
			}

			var axis = MoveAction.ReadValue<Vector2>();
			var characterController = _ownedPlayer.CharacterControlelr;

			Vector3 inputDirection = new Vector3(axis.x, 0.0f, axis.y).normalized;

			Vector3 moveDirection;

			//Controller
			moveDirection = MoveDirectionTPS(_ownedPlayer.transform, inputDirection);

			//Surface data

			bool hitFloor = Physics.Raycast
			(
				_ownedPlayer.transform.position + Vector3.up,
				Vector3.down * 2,
				out var raycastHit, _groundCheckLayer
			);


			if (hitFloor)
			{
				moveDirection = GeometryUtils.ProjectOnPlane(raycastHit.normal, moveDirection);
				Debug.DrawLine(_ownedPlayer.transform.position, _ownedPlayer.transform.position + moveDirection, Color.magenta);
			}

			var inertiaChangeRate = _isGrounded
				? InertiaChangeRate
				: FlyInertiaChangeRate;

			moveDirection *= MovementSpeed;
			var newMoveDir = Vector3.Lerp(_previousMoveDirection, moveDirection, Time.deltaTime * inertiaChangeRate);
			var applyVelocity = newMoveDir;
			if (_dashForce != 0)
			{
				_currenDashTime -= Time.deltaTime;
				if (_currenDashTime <= 0)
				{
					_dashForce = 0;
				}

				applyVelocity += moveDirection.normalized * _dashForce;
			}

			var overallMoveDirection = new Vector3(0f, _verticalVelocity, 0f) + applyVelocity;
			characterController.Move(overallMoveDirection * Time.deltaTime);
			CameraManager.Instance.CameraFollower.position = _ownedPlayer.transform.position + CameraFollowerOffsetPosition;
			_previousMoveDirection = newMoveDir;
		}

		private Vector3 MoveDirectionTPS
		(
			Transform playerRootTransform,
			Vector3 inputDirection
		)
		{
			var isInputExists = inputDirection != Vector3.zero;
			var targetRotationY = Mathf.Atan2(inputDirection.x, inputDirection.z) *
				Mathf.Rad2Deg + CameraManager.Instance.Camera.transform.eulerAngles.y;

			var targetRotation = isInputExists
				? Quaternion.Euler
				(
					playerRootTransform.transform.eulerAngles.x,
					targetRotationY,
					playerRootTransform.transform.eulerAngles.z
				)
				: playerRootTransform.transform.rotation;


			playerRootTransform.transform.rotation =
				Quaternion.Slerp
				(
					playerRootTransform.transform.rotation,
					targetRotation,
					20f * Time.deltaTime
				);

			var moveDirection =
				isInputExists
					? Quaternion.Euler(0.0f, targetRotationY, 0.0f) * Vector3.forward
					: Vector3.zero;

			return moveDirection;
		}

		private void CheckOrbAppearance()
		{
			var isOrbNear = OrbManager.Instance.TryGetOrb(_currentPlayerId, _ownedPlayer.transform.position, out CurrentDetectedOrb);
			if (_nearOrb != isOrbNear)
			{
				_nearOrb = isOrbNear;
				UIManager.Instance.SetActiveOrbWidget(_nearOrb ? CurrentDetectedOrb._orbData : null);
			}
		}


		private bool _isGrounded = false;
		private float _verticalVelocity = 0;
		private float _jumpTimeoutDelta;

		[BoxGroup("Gravity'n'Jump")] public float JumpTimeout;
		[BoxGroup("Gravity'n'Jump")] public float JumpStationaryVelocity = 10;
		[BoxGroup("Gravity'n'Jump")] public float JumpHeight;
		[BoxGroup("Gravity'n'Jump")] public float Gravity;
		[BoxGroup("Gravity'n'Jump")] public float TerminalVelocity;
		[BoxGroup("Gravity'n'Jump")] public Vector3 GroundCheckOffsetPosition;
		[BoxGroup("Gravity'n'Jump")] public float GroundCheckRadius;
		private LayerMask _groundCheckLayer;


		private void CheckGround()
		{
			var playerPosition = _ownedPlayer.transform.position;
			Vector3 spherePosition = playerPosition + GroundCheckOffsetPosition;
			_isGrounded = Physics.CheckSphere(spherePosition, GroundCheckRadius, _groundCheckLayer, QueryTriggerInteraction.Ignore);
			CustomDebug.DrawSphere(GroundCheckRadius, spherePosition, Color.green);
		}

		private void JumpAndGravity()
		{
			if (_blockMotion) return;
			if (_isGrounded)
			{
				if (_verticalVelocity < 0f)
				{
					_verticalVelocity = Mathf.Lerp(_verticalVelocity, JumpStationaryVelocity, Time.deltaTime * 10f);
				}

				if (_jumpTimeoutDelta >= 0.0f)
				{
					_jumpTimeoutDelta -= Time.deltaTime;
				}

				if (JumpAction.WasPressedThisFrame() && _jumpTimeoutDelta <= 0.0f)
				{
					// the square root of H * -2 * G = how much velocity needed to reach desired height
					_verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);

					// update animator if using character
				}
			}
			else
			{
				_jumpTimeoutDelta = JumpTimeout;

				// apply gravity over time if under terminal (multiply by delta time twice to linearly speed up over time)
				if (_verticalVelocity > TerminalVelocity)
				{
					_verticalVelocity += Gravity * Time.deltaTime;
				}
			}
		}

		private void UseOrbAction()
		{
			if (CheckAction(action1, 0)) return;
			if (CheckAction(action2, 1)) return;
			if (CheckAction(action3, 2)) return;
			if (CheckAction(action4, 3)) return;
		}

		private bool CheckAction(InputAction action, int slot)
		{
			if (!action.WasPressedThisFrame()) return false;
			if (_nearOrb)
			{
				AddSlot(slot, CurrentDetectedOrb._orbData);
				OrbManager.Instance.RechargeOrb(CurrentDetectedOrb);
				CurrentDetectedOrb = null;
				return true;
			}

			//Debug.LogError("frameC"Time.frameCount);
			UseSlotAsync(slot);
			//UseSlot(slot);
			return true;
		}

		private void AddSlot(int slot, OrbData currentSelectedorbData)
		{
			_orbsSpells[slot].SetSpell(currentSelectedorbData);
			OnAddSpell?.Invoke(slot, currentSelectedorbData);
			OnManaChanged?.Invoke(_currentMP, _maxMP);
		}

		private void BindActions()
		{
			action1 = InputSystem.actions.FindAction("UpSpell");
			action2 = InputSystem.actions.FindAction("RightSpell");
			action3 = InputSystem.actions.FindAction("DownSpell");
			action4 = InputSystem.actions.FindAction("LeftSpell");
			MoveAction = InputSystem.actions.FindAction("Movement");
			LookAround = InputSystem.actions.FindAction("LookAround");
			JumpAction = InputSystem.actions.FindAction("Jump");
			TargetFocusAction = InputSystem.actions.FindAction("FocusOnTarget");
			NextRightFocus = InputSystem.actions.FindAction("NextRightFocus");
			NextLeftFocus = InputSystem.actions.FindAction("NextLeftFocus");
		}

		private void RegenMana()
		{
			_regenManaTween = Tween.Delay(ManaRegenTime, RegenMana);
			if (_ownedPlayer == null) return;
			if (_currentMP >= _maxMP) return;
			_currentMP++;
			OnManaChanged?.Invoke(_currentMP, _maxMP);
		}

		public void IncreaseMaxMana(int manaToIncrese)
		{
			_maxMP += manaToIncrese;
			OnManaChanged?.Invoke(_currentMP, _maxMP);
		}


		private void UseSlot(int slotId)
		{
			if (_isCasting) return;
			ref var orb = ref _orbsSpells[slotId];
			if (!orb.IsSpellInitialized)
				return;
			var orbData = orb.OrbData;

			if (_currentMP < orbData.MPCost) return;

			if (orb.NumberOfUsages != Consts.INFINITE_USAGES)
				orb.NumberOfUsages--;

			_currentMP -= orbData.MPCost;
			OnCastSpell?.Invoke(slotId, orb.NumberOfUsages);
			if (orb.NumberOfUsages == 0)
			{
				OnRemoveSpell?.Invoke(slotId);
				orb.ResetSpell();
			}

			OnManaChanged?.Invoke(_currentMP, _maxMP);
			_isCasting = true;
		}


		public void OnDamageMade()
		{
			_cts.Cancel();
			_cts.Dispose();
			_isSpellSequenceInProgress = false;
			_blockMotion = false;
			_cts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
		}

		private CancellationTokenSource _cts;
		private bool _isSpellSequenceInProgress;
		private bool _blockMotion;


		private async Awaitable UseSlotSequence(OrbSpell orb, int slotId)
		{
			try
			{
				_isSpellSequenceInProgress = true;
				var orbData = orb.OrbData;

				_blockMotion = orbData.BlockMotionWhileCasting;
				await Awaitable.WaitForSecondsAsync(orbData.BeforeCastTime, _cts.Token);

				if (orb.NumberOfUsages != Consts.INFINITE_USAGES)
					orb.NumberOfUsages--;

				_currentMP -= orbData.MPCost;
				OnCastSpell?.Invoke(slotId, orb.NumberOfUsages);
				orbData.Activate();
				if (orb.NumberOfUsages == 0)
				{
					OnRemoveSpell?.Invoke(slotId);
					orb.ResetSpell();
				}

				OnManaChanged?.Invoke(_currentMP, _maxMP);

				_blockMotion = orbData.BlockMotionWhileUse;
				await Awaitable.WaitForSecondsAsync(orbData.AfterCastTime, _cts.Token);


				_blockMotion = false;
				_isSpellSequenceInProgress = false;
			}
			catch (Exception e)
			{
				Debug.LogError(e);
				throw;
			}
		}


		private async Awaitable UseSlotAsync(int slotId)
		{
			var orb = _orbsSpells[slotId];
			if (!orb.IsSpellInitialized) return;
			var orbData = orb.OrbData;
			if (_currentMP < orbData.MPCost) return;

			if (_isSpellSequenceInProgress) return;
			try
			{
				await UseSlotSequence(orb, slotId);
			}
			catch (Exception e)
			{
				//Debug.LogError("");
			}
		}


		public void ProvidePlayer(Player player)
		{
			_currentPlayerId = player.OwnerId;

			_ownedPlayer = player;
		}


		private float _currenDashTime = 0.2f;
		private float _dashForce;

		public void AddDashForce(float force, float time)
		{
			_currenDashTime = time;
			_dashForce = force;
		}

		private List<OrbData> _shuffleData = new List<OrbData>(100);

		public bool TyGetNextOrb(out OrbData orbData)
		{
			if (OrbDeck.Count == 0)
			{
				orbData = null;
				return false;
			}

			foreach (var orb in OrbDeck)
			{
				for (int i = 0; i < orb.Count; i++)
				{
					_shuffleData.Add(orb.OrbData);
				}
			}

			_shuffleData.Shuffle();

			var id = UnityEngine.Random.Range(0, _shuffleData.Count);
			var nextOrb = _shuffleData[id];
			_shuffleData.Clear();

			for (int i = OrbDeck.Count - 1; i >= 0; i--)
			{
				var orb = OrbDeck[i];
				if (orb.OrbData == nextOrb)
				{
					orb.Count -= 1;

					if (orb.Count == 0)
					{
						OrbDeck.RemoveAt(i);
					}

					break;
				}
			}
			SpellsCount--;
			orbData = nextOrb;
			return true;
		}
	}

	[Serializable]
	public class OrbCountInDeck
	{
		public int Count;
		public OrbData OrbData;
	}
}