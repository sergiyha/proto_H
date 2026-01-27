using FishNet;
using FishNet.Object;
using Prototype.GlobalManagers;
using UnityEngine;

namespace Prototype.Orbs
{
	[CreateAssetMenu(fileName = "PerfectShell", menuName = "Scriptable Objects/PerfectShell")]
	public class PerfectShellOrb : OrbData
	{
		public NetworkObject PerfectshellObject;
		public float TimeToStay;


		public override void Activate()
		{
			var direction = CameraManager.Instance.Camera.transform.forward;
			var mainPlayer = PlayerManager.Instance.MainPlayer;

			Player target = null;
			if (PlayerManager.Instance.Focused)
			{
				target = PlayerManager.Instance.FocusedPlayer;

				direction = target.transform.position - mainPlayer.transform.position;
			}

			direction.y = 0;
			direction = direction.normalized;

			var netObject = Instantiate(PerfectshellObject, mainPlayer.transform.position, Quaternion.identity);
			netObject.transform.forward = direction;
			InstanceFinder.ServerManager.Spawn(netObject, InstanceFinder.ClientManager.Connection);
			netObject.GetComponent<PerfectShellNetObject>().Init(TimeToStay);
		}
	}
}