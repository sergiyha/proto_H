using FishNet.Object;
using UnityEngine;

public class PerfectShellNetObject : NetworkBehaviour
{
	private float _destroyTimer;

	public void Init(float timeToDestroy)
	{
		_destroyTimer = timeToDestroy;
	}

	public void Update()
	{
		if (Owner.IsLocalClient)
		{
			_destroyTimer -= Time.deltaTime;
			if (_destroyTimer <= 0)
			{
				
				Despawn();
			}
		}
	}
}