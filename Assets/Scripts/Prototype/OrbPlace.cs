using FishNet;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using PrimeTween;
using Prototype.GlobalManagers;
using UnityEngine;

public class OrbPlace : NetworkBehaviour
{
	private Tween _tween;
	private Tween _resetOrbTween;
	private Tween _startTween;
	public OrbData _orbData;
	public GameObject OrbVisual;
	public float ResetOrbTime = 6;

	public override void OnStartClient()
	{
		_occupiedId.OnChange += InitOrbs;
		base.OnStartClient();
	}

	public override void OnStopClient()
	{
		_occupiedId.OnChange -= InitOrbs;
		base.OnStartClient();
	}

	private void InitOrbs(int prev, int next, bool asserver)
	{
		if (asserver) return;
		if (next == NetworkManager.ClientManager.Connection.ClientId)
		{
			ResetOrbOnClient();
		}
	}

	public override void OnStartNetwork()
	{
		var nextPos = new Vector3(OrbVisual.transform.position.x, OrbVisual.transform.position.y + 1, OrbVisual.transform.position.z);
		var basePos = new Vector3(OrbVisual.transform.position.x, OrbVisual.transform.position.y, OrbVisual.transform.position.z);
		_tween = Tween.Custom
		(
			0f,
			1f,
			2f,
			(value) => { OrbVisual.transform.position = Vector3.Lerp(basePos, nextPos, value); },
			Ease.Linear,
			-1,
			CycleMode.Yoyo);
		_tween.isPaused = true;

		_startTween = Tween.Delay(Random.Range(0f, 4f), () => { _tween.isPaused = false; });
		base.OnStartNetwork();
	}


	private void Update()
	{
		OrbVisual.gameObject.SetActive(_active.Value);
	}


	private readonly SyncVar<bool> _active = new SyncVar<bool>(true, new SyncTypeSettings(WritePermission.ClientUnsynchronized));
	private readonly SyncVar<int> _occupiedId = new SyncVar<int>(-1, new SyncTypeSettings(WritePermission.ServerOnly));

	public bool Active
	{
		get => _active.Value;
	}

	public int OccupiedId
	{
		get => _occupiedId.Value;
	}

	public void SetOccupation(int occupiedId)
	{
		_occupiedId.Value = occupiedId;
		//TryResetOrbOnClient(InstanceFinder.ServerManager.Clients[_occupiedId.Value]);
	}

	[ServerRpc(RequireOwnership = false, RunLocally = true)]
	public void ResetOrb()
	{
		_active.Value = false;
		if (IsHostStarted)
			_resetOrbTween = Tween.Delay(ResetOrbTime, () => { TryResetOrbOnClient(InstanceFinder.ServerManager.Clients[_occupiedId.Value]); });
	}

	[TargetRpc()]
	private void TryResetOrbOnClient(NetworkConnection connection)
	{
		ResetOrbOnClient();
	}

	private void ResetOrbOnClient()
	{
		if (PlayerManager.Instance.TyGetNextOrb(out var orb))
		{
//			Debug.LogError("Here");
			_orbData = orb;
			MakeActive();
		}
	}

	[ServerRpc(RequireOwnership = false)]
	public void MakeActive()
	{
		_active.Value = true;
	}


	private void OnDestroy()
	{
		_resetOrbTween.Stop();
		_tween.Stop();
		_startTween.Stop();
	}
}