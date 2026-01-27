using Prototype.GlobalManagers;
using UnityEngine;

namespace Prototype.Orbs
{
	[CreateAssetMenu(fileName = "Dashorb", menuName = "Scriptable Objects/Dashorb")]
	public class DashOrb : OrbData
	{
		[SerializeField]
		private float _force;
		[SerializeField]
		private float _dashTime;
		public override void Activate()
		{
			PlayerManager.Instance.AddDashForce(_force,_dashTime);
		}
	}
}