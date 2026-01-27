using UnityEngine;

namespace Utils.Results
{
	public enum OptionState
	{
		None,
		Success,
		Failure
	}

	public struct Option
	{
		public OptionState State;

		public static Option  Failure()
		{
			return new Option { State = OptionState.Failure };
		}
		
		public static Option  Success()
		{
			return new Option { State = OptionState.Success };
		}
	}

	public struct ContentOption<T>
	{
		public OptionState State;
		public T Result;

		public ContentOption(T result, OptionState state)
		{
			Result = result;
			State = state;
		}


		public static ContentOption<T> ReturnFailure(T result = default)
		{
			return new ContentOption<T>(result, OptionState.Failure);
		}
	}
}