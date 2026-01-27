using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Hologryph.Sand.Editor.AssetBundles
{
	public static class AddressableUtils
	{
		public static IEnumerator LoadAssetsByLabel<T>(Action<AsyncOperationHandle<IList<T>>> accessLoadHandler, IEnumerable labels)
			where T : UnityEngine.Object
		{
			var locationsHandle = Addressables.LoadResourceLocationsAsync(labels, Addressables.MergeMode.None, typeof(T));
			while (!locationsHandle.IsDone)
			{
				yield return new WaitForEndOfFrame();
			}

			AsyncOperationHandle<IList<T>> handleAssets = Addressables.LoadAssetsAsync<T>(locationsHandle.Result, null, true);

			while (!handleAssets.IsDone)
			{
				yield return new WaitForEndOfFrame();
			}

			if (locationsHandle.IsValid())
				Addressables.Release(locationsHandle);

			accessLoadHandler(handleAssets);
		}
		
		// public static IEnumerator LoadAssetsByLabel<T>(Action<AsyncOperationHandle<IList<T>>> accessLoadHandler, IEnumerable labels)
		// 	where T : UnityEngine.Object
		// {
		// 	var locationsHandle = Addressables.LoadResourceLocationsAsync(labels, Addressables.MergeMode.None, typeof(T));
		// 	while (!locationsHandle.IsDone)
		// 	{
		// 		yield return new SkipFrameInstruction();
		// 	}
		//
		// 	AsyncOperationHandle<IList<T>> handleAssets = Addressables.LoadAssetsAsync<T>(locationsHandle.Result, null, true);
		// 	Addressables.LoadAssetsAsync()
		// 	while (!handleAssets.IsDone)
		// 	{
		// 		yield return new SkipFrameInstruction();
		// 	}
		//
		// 	if (locationsHandle.IsValid())
		// 		Addressables.Release(locationsHandle);
		//
		// 	accessLoadHandler(handleAssets);
		// }
	}
}