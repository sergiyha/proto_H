using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Prototype.GlobalManagers
{
	public interface ImanagetInitializable
	{
		void Init();

		void OnAfterInit();
	}

	public class MonoSceneManager<T> : MonoBehaviour, ImanagetInitializable where T : MonoBehaviour
	{
		public static T Instance => (T)_instance;
		private static Object _instance;

		public void Init()
		{
			if (Instance == null)
			{
				_instance = this;
			}
		}

		public virtual void OnAfterInit()
		{
		}

		public virtual void OnDestroy()
		{
			_instance = null;
		}
	}
}