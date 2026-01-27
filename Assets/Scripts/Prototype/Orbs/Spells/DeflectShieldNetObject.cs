using FishNet.Connection;
using FishNet.Object;
using Prototype.GlobalManagers;
using UnityEngine;

public class DeflectShieldNetObject : NetworkBehaviour
{
	private Transform _follow;
	private float _timeToLive;

	public void Init(Transform mainPlayerTransform, float timeToLive)
	{
		_follow = mainPlayerTransform;
		_timeToLive = timeToLive;
	}

	public void Update()
	{
		if (IsOwner)
		{
			transform.position = _follow.transform.position;
			_timeToLive -= Time.deltaTime;
			if (_timeToLive <= 0) Despawn();
		}
	}

	[TargetRpc]
	public void Deflect(NetworkConnection netConenction,NetworkObject target,string orbName)
	{
		Debug.LogError("here is me target");
		var data = OrbManager.Instance.GetOrbData(orbName);
		if (data is IDeflactableOrb deflect)
		{
			deflect.Activate(target.transform);
		}
	}
}