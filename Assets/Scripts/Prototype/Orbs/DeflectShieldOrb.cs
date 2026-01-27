using FishNet;
using FishNet.Object;
using Prototype.GlobalManagers;
using UnityEngine;

namespace Prototype.Orbs
{
	[CreateAssetMenu(fileName = "DeflectShieldOrb", menuName = "Scriptable Objects/DeflectShield")]
	public class DeflectShieldOrb : OrbData
	{
		public NetworkObject _networkObject;
		public float TimeToLive;
		public override void Activate()
		{
			var playerPosition = PlayerManager.Instance.MainPlayer.transform.position;
			var netObject = Instantiate(_networkObject, playerPosition, Quaternion.identity);
			InstanceFinder.ServerManager.Spawn(netObject, InstanceFinder.ClientManager.Connection);
			var shield = netObject.GetComponent<DeflectShieldNetObject>();
			shield.Init(PlayerManager.Instance.MainPlayer.transform,TimeToLive);
		}
		
	}
}
