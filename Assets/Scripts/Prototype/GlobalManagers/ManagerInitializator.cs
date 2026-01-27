using Prototype.GlobalManagers;
using UnityEngine;

public class ManagerInitializator : MonoBehaviour
{
	public void Awake()
	{
		foreach (var manager in GetComponents<ImanagetInitializable>())
		{
			manager.Init();
		}
		foreach (var manager in GetComponents<ImanagetInitializable>())
		{
			manager.OnAfterInit();
		}
	}
}