using System.Collections.Generic;
using UnityEngine;


namespace Prototype.GlobalManagers
{
	public class OtherPlayersManager : MonoSceneManager<OtherPlayersManager>
	{
		[SerializeField] private List<Player> _players = new();


		public void AddOtherPlayer(Player player)
		{
			_players.Add(player);
		}

		public void RemoveOtherPlayer(Player player)
		{
			_players.Remove(player);
		}

		public bool TryGetPlayerToFocus(Player player, out Player target)
		{
			float score = float.MaxValue;
			target = null;

			if (_players.Count == 0)
			{
				target = null;
				return false;
			}

			var cameraTransform = CameraManager.Instance.Camera.transform;

			var cameraForward = cameraTransform;
			foreach (var focusTarget in _players)
			{
				if (focusTarget.Health <= 0)
				{
					continue;
				}

				var toPlayerVector = (player.transform.position - focusTarget.transform.position).normalized;
				var currentTargetScore = Vector3.Dot(toPlayerVector, cameraForward.forward);
				if (score > currentTargetScore)
				{
					target = focusTarget;
					score = currentTargetScore;
				}
			}

			if (target == null)
			{
				return false;
			}

			return true;
		}

		public bool TryGetNext(bool right, Player current, Player player, out Player next)
		{
			var forwardToCurrentTarget = (current.transform.position - player.transform.position).normalized;
			next = null;
			var score = float.MaxValue;
			foreach (var target in _players)
			{
				var forwardToTarget = (target.transform.position - player.transform.position).normalized;
				if (current == target || target.Health <= 0)
					continue;
				var angle = Vector3.SignedAngle(forwardToCurrentTarget, forwardToTarget, Vector3.up);
				var currentTargetScore = right switch
				{
					true when angle < 0 => 360 + angle,
					false when angle > 0 => 360 - angle,
					_ => Mathf.Abs(angle)
				};

				if (score > currentTargetScore)
				{
					score = currentTargetScore;
					next = target;
				}
			}

			if (next == null)
			{
				next = current;
				return false;
			}

			return true;
		}
	}
}