using System;
using System.Threading;
using PrimeTween;
using UnityEngine;

public class Test : MonoBehaviour
{
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	private CancellationTokenSource _cts;
	private Awaitable _awaitable;

	void Start()
	{
		_cts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);

		try
		{
			_awaitable =  Do(_cts);
		}
		catch (Exception e)
		{
			Debug.LogError("Cancel");
		}
		
		var tween = Tween.Delay(1).OnComplete(() =>
		{
			Debug.LogError("1 stop");
			_cts.Cancel();
		});
		// var tween2 = Tween.Delay(0.5f).OnComplete(() =>
		// {
		// 	tween.Stop();
		// 	Debug.LogError("0.5f stop");
		// });
	}

	public async Awaitable Do(CancellationTokenSource cts)
	{
		try
		{
			await DoAsync(2f, 2f, cts);
		}
		catch (Exception e)
		{
			Debug.LogError("Cancel");
		}

		// try
		// {
		// 	_awaitable = DoAsync(2f, 2f, cts);
		// 	await _awaitable;
		// }
		// catch (Exception e)
		// {
		// 	Debug.LogError("Cancel");
		// }
	}

	// Update is called once per frame
	void Update()
	{
		Debug.LogError(_awaitable.IsCompleted);
	}

	public async Awaitable DoAsync(float castTime, float usageTime, CancellationTokenSource cts)
	{
		await Awaitable.WaitForSecondsAsync(castTime, cts.Token);
		Debug.LogError("Cast");
		await Awaitable.WaitForSecondsAsync(usageTime, cts.Token);
		Debug.LogError("Usage");
	}
}