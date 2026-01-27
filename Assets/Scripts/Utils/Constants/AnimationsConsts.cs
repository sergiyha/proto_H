using System.Collections.Generic;
using UnityEngine;

namespace Utils.Constants
{
	public static class AnimationsConsts
	{
		public static class ItemStates
		{
			public enum State : byte
			{
				None = 0,
				Handling = 1,
				Operating = 2,  
				Reloading = 3,
				Interacting = 4,
				HoldInteracting = 5
			}

			public const string Operating = nameof(State.Operating);
			public const string Reloading = nameof(State.Reloading);
			public const string Handling = nameof(State.Handling);


			public static int OperatingAnimState = Animator.StringToHash(Operating);
			public static int HandlingAnimState = Animator.StringToHash(Handling);
			public static int ReloadingAnimState = Animator.StringToHash(Reloading);

			public static string[] AllStates = { Operating, Handling };

			public static Dictionary<State, string> StatesNameMap = new()
			{
				{ State.Handling, Handling },
				{ State.Operating, Operating },
				{ State.Reloading, Reloading }
			};

			public static Dictionary<State, int> StatesAnimationHashNameMap = new()
			{
				{ State.Handling, HandlingAnimState },
				{ State.Operating, OperatingAnimState },
				{ State.Reloading, ReloadingAnimState }
			};
		}
	}

	public class CharacterAnimations
	{
		///public CharacterAnimations(string entityGeneralName)
		private static Dictionary<AnimationsConsts.ItemStates.State, int> allAnimations = new();
	}
}