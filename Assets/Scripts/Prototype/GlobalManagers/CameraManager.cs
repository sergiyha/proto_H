using Prototype.GlobalManagers;
using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoSceneManager<CameraManager>
{
	public Camera Camera;
	public CinemachineBrain Camerabrain;
	[SerializeField] public Transform CameraFollower;
	[SerializeField] public Transform ActualCameraFollower;

	private void Update()
	{
		Camerabrain.ManualUpdate();
	}
}