using FishNet.Object;
using UnityEngine;

public class Player : NetworkBehaviour{
	public override void OnStartClient()
	{
		Debug.LogError($"{IsOwner} {Owner}");
		base.OnStartClient();
	}

	public void Update()
	{
		Debug.LogError($"{IsOwner}");
	}
}
