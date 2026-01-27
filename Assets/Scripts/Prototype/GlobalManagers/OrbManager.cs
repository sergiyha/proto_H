using System;
using FishNet.Managing;
using UnityEngine;

namespace Prototype.GlobalManagers
{
	[Serializable]
	public class OccupationOrbGroup
	{
		public OrbPlace[] Orbs;
		public Transform PlayerSpawn;
	}

	public class OrbManager : MonoSceneManager<OrbManager>
	{
		public OrbData[] _allOrbs;
		public OrbPlace[] _orbPlaces;
		public float DetectByPlayerRadius;

		[SerializeField] private OccupationOrbGroup[] OrbsGroups;

		private int _connectionCount = 0;

		public Transform OccupyOrbPlaces(int clientId)
		{
			var orbGroup = OrbsGroups[_connectionCount];

			foreach (var orbPlace in orbGroup.Orbs)
			{
				orbPlace.SetOccupation(clientId);
			}

			_connectionCount++;

			return orbGroup.PlayerSpawn;
		}

		public bool TryGetOrb(int playerId, Vector3 playerPosition, out OrbPlace orbData)
		{
			foreach (var orb in _orbPlaces)
			{
				// var one = playerId == orb.OccupiedId;
				// var two = orb.Active;
				// var tree = (orb.transform.position - playerPosition).magnitude <= DetectByPlayerRadius;
				//
				// if (one)
				// {
				// 	Debug.LogError($"{two} {tree}");
				// 	GameObject.CreatePrimitive(PrimitiveType.Cube).transform.position = orb.transform.position;
				// }

				if (playerId == orb.OccupiedId &&
				    orb.Active &&
				    (orb.transform.position - playerPosition).magnitude <= DetectByPlayerRadius)
				{
					orbData = orb;
					return true;
				}
			}

			orbData = null;
			return false;
		}

		private void OnDrawGizmos()
		{
			foreach (var orb in _orbPlaces)
			{
				Gizmos.color = Color.green;
				Gizmos.DrawWireSphere(orb.transform.position, DetectByPlayerRadius);
			}
		}

		public void RechargeOrb(OrbPlace currentDetectedOrb)
		{
			currentDetectedOrb.ResetOrb();
		}

		public OrbData GetOrbData(string name)
		{
			foreach (var orb in _allOrbs)
			{
				if (orb.name == name) return orb;
			}

			return null;
		}
	}
}