using System.Threading;
using System.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Pool;
using Utils.Results;

namespace Utils
{
	public static class Tasks
	{
		public static async Task<Option> Delay(float duration, UnityCancellationToken ct = default)
		{
			var option = new Option { State = OptionState.Failure };
			var t = duration;


			while (t >= 0 && !ct.IsCancellationRequested())
			{
				t -= Time.deltaTime;
				await Task.Yield();
			}

			if (ct.IsCancellationRequested()) return option;

			option.State = OptionState.Success;
			return option;
		}
	}

	public class UnityCancellationTokenSource
	{
		public static UnityCancellationTokenSource Get()
		{
			var token = GenericPool<UnityCancellationTokenSource>.Get();
			token._canceled = false;
			return token;
		}

		public static void Release([CanBeNull] UnityCancellationTokenSource uct)
		{
			if (uct == null) return;
			uct._canceled = false;
			GenericPool<UnityCancellationTokenSource>.Release(uct);
		}

		public void Reset()
		{
			_canceled = false;
		}

		public void Cancel()
		{
			_canceled = true;
		}

		private bool _canceled;

		public bool IsCancelled()
		{
			return _canceled;
		}
	}

	public struct UnityCancellationToken
	{
		public UnityCancellationToken(UnityCancellationTokenSource ucts)
		{
			_ucts = ucts;
		}

		public void SetTokenSource(UnityCancellationTokenSource source)
		{
			if (_ucts != null)
			{
				Debug.LogError("ct already set");
				return;
			}

			_ucts = source;
		}

		public void Reset()
		{
			_ucts.Reset();
		}

		public bool IsCancellationRequested()
		{
			if (!Application.isPlaying) return true;
			return _ucts != null && _ucts.IsCancelled();
		}

		public void Cancel()
		{
			_ucts?.Cancel();
		}

		private UnityCancellationTokenSource _ucts;
	}
}