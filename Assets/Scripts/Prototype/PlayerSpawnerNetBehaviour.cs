using FishNet;
using FishNet.Connection;
using FishNet.Object;
using Prototype.GlobalManagers;

namespace Prototype
{
	public class PlayerSpawnerNetBehaviour : NetworkBehaviour
	{
		public NetworkObject _playerObject;
		public bool AddToGlobalScene;

		[ServerRpc(RequireOwnership = false)]
		public void SpawnPlayer(NetworkConnection connection)
		{
			var playerSpawn = OrbManager.Instance.OccupyOrbPlaces(connection.ClientId);
			NetworkObject nob =
				InstanceFinder.NetworkManager.GetPooledInstantiated(_playerObject, playerSpawn.transform.position, playerSpawn.transform.rotation, true);

			InstanceFinder.NetworkManager.ServerManager.Spawn(nob, connection);
			if (AddToGlobalScene)
			{
				InstanceFinder.NetworkManager.SceneManager.AddOwnerToDefaultScene(nob);
			}
		}

		public override void OnStartClient()
		{
			SpawnPlayer(InstanceFinder.ClientManager.Connection);
			base.OnStartClient();
		}
	}
}