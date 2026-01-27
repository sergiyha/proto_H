using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Steamworks;
using UnityEngine;
using Utils;
using Utils.Constants;
using Utils.Memory;
using Utils.Results;

public static class SteamAPILite
{
	public struct CustomSteamCallResult<T>
	{
		public T Param;
		public bool Biofailure;
	}

	public struct LobbyDataResult
	{
		public string Name;
		public string GameState;
		public CSteamID LobbyId;
		public int PlayersNum;
	}

	public static async Task<Option> RequestLobbies(List<LobbyDataResult> buffer)
	{
		if (!SteamAPI.IsSteamRunning()) return new Option { State = OptionState.Failure };

		var result = await RequestLobbies();
		if (result.State == OptionState.Failure)
			return new Option { State = OptionState.Failure };

		for (int i = 0; i < result.Result.m_nLobbiesMatching; i++)
		{
			CSteamID lobbyId = SteamMatchmaking.GetLobbyByIndex(i);
			var playersCount = SteamMatchmaking.GetNumLobbyMembers(lobbyId);
			var lobbyName = SteamMatchmaking.GetLobbyData(lobbyId, LobbyConstants.LobbyNameKey);
			var gameState = SteamMatchmaking.GetLobbyData(lobbyId, LobbyConstants.CurrentGameStateKey);
			buffer.Add(new LobbyDataResult { LobbyId = lobbyId, Name = lobbyName, PlayersNum = playersCount, GameState = gameState });
		}

		return new Option { State = OptionState.Success };
	}

	public static async Task<ContentOption<String>> GetPersonaName(CSteamID steamID, UnityCancellationToken ct = default)
	{
		var needToBeRequested = SteamFriends.RequestUserInformation(steamID, true);

		bool nameRetrieved = false;

		void NameRequest(PersonaStateChange_t request)
		{
			if ((CSteamID)request.m_ulSteamID == steamID)
			{
				nameRetrieved = true;
			}
		}

		if (needToBeRequested)
		{
			using var callback = Callback<PersonaStateChange_t>.Create(NameRequest);
			while (!nameRetrieved && !ct.IsCancellationRequested())
			{
				await Task.Yield();
			}

			if (ct.IsCancellationRequested())
			{
				return ContentOption<string>.ReturnFailure();
			}
		}

		var name = SteamFriends.GetFriendPersonaName(steamID);
		return new ContentOption<string>(name, OptionState.Success);
	}

	private static Texture2D GetSteamImageAsTexture2D(int iImage)
	{
		Texture2D ret = null;
		bool bIsValid = SteamUtils.GetImageSize(iImage, out var imageWidth, out var imageHeight);

		if (bIsValid)
		{
			byte[] image = new byte[imageWidth * imageHeight * 4];
			byte[] imageReverse = new byte[image.Length];

			bIsValid = SteamUtils.GetImageRGBA(iImage, image, (int)(imageWidth * imageHeight * 4));

			if (bIsValid)
			{
				for (int y = 0; y < imageHeight; y++) //reverse image 
				{
					//TODO: Copilot Suggests
					Buffer.BlockCopy(image, y * (int)imageWidth * 4, imageReverse, ((int)imageHeight - y - 1) * (int)imageWidth * 4, (int)imageWidth * 4);
				}

				ret = new Texture2D((int)imageWidth, (int)imageHeight, TextureFormat.RGBA32, false, true);
				ret.LoadRawTextureData(imageReverse);
				ret.Apply();
			}
		}

		return ret;
	}


	public static async Task<ContentOption<Texture2D>> GetLargeAvatar(CSteamID id, UnityCancellationToken ct = default, int depth = 0)
	{
		// See docs for when this is valid. Also for other sizes.
		//https://partner.steamgames.com/doc/api/ISteamFriends?l#AvatarImageLoaded_t
		if (depth == 2)
		{
			Debug.LogError("Depth limit exceeded");
			return ContentOption<Texture2D>.ReturnFailure();
		}

		int mIImage = SteamFriends.GetLargeFriendAvatar(id);

		if (mIImage == 0)
		{
			//no avatar
			return ContentOption<Texture2D>.ReturnFailure();
		}

		if (mIImage == -1)
		{
			//avatar need to be loaded
			//todo: timeout;
			using var callback = Callback<AvatarImageLoaded_t>.Create(AvatarLoaded);
			while (mIImage == -1 && !ct.IsCancellationRequested())
			{
				Debug.LogError("Waiting for image loading");
				await Task.Yield();
			}

			if (ct.IsCancellationRequested())
			{
				return ContentOption<Texture2D>.ReturnFailure();
			}

			return await GetLargeAvatar(id, ct, depth + 1);
		}

		void AvatarLoaded(AvatarImageLoaded_t param)
		{
			if (param.m_steamID != id) return; //check if correct image was loaded for this request
			mIImage = param.m_iImage;
		}

		Texture2D avatar = GetSteamImageAsTexture2D(mIImage);

		return new ContentOption<Texture2D> { Result = avatar, State = OptionState.Success };
	}


	public static async Task<ContentOption<LobbyEnter_t>> JoinLobby(CSteamID lobbySteamID, UnityCancellationToken cancellationToken = default)
	{
		var steamAPICallT = SteamMatchmaking.JoinLobby(lobbySteamID);
		return await WaitCallResult<LobbyEnter_t>(steamAPICallT, cancellationToken);
	}

	public static async Task<ContentOption<LobbyCreated_t>> CreateLobby(ELobbyType lobbyType, int maxPlayers, UnityCancellationToken ct = default)
	{
		var steamAPICallT = SteamMatchmaking.CreateLobby(lobbyType, maxPlayers);
		return await WaitCallResult<LobbyCreated_t>(steamAPICallT, ct);
	}

	public static async Task<ContentOption<LobbyMatchList_t>> RequestLobbies(UnityCancellationToken ct = default)
	{
		var steamAPICallT = SteamMatchmaking.RequestLobbyList();
		return await WaitCallResult<LobbyMatchList_t>(steamAPICallT, ct);
	}

	private static async Task<ContentOption<TSteamOperation>> WaitCallResult<TSteamOperation>(SteamAPICall_t steamAPICallT, UnityCancellationToken ct = default)
		where TSteamOperation : struct
	{
		ContentOption<TSteamOperation> result = default;
		bool completed = false;

		void OnOperationComplete(TSteamOperation param, bool biofailure)
		{
			result = new ContentOption<TSteamOperation>()
			{
				State = biofailure ? OptionState.Failure : OptionState.Success,
				Result = param
			};
			completed = true;
		}

		using var callResult = CallResult<TSteamOperation>.Create(OnOperationComplete);
		callResult.Set(steamAPICallT);
		while (!completed && !ct.IsCancellationRequested())
		{
			await Task.Yield();
		}

		if (ct.IsCancellationRequested()) return ContentOption<TSteamOperation>.ReturnFailure();

		return result;
	}

	public static async Task<ContentOption<SteamRelayNetworkStatus_t>> InitRelayNetworking(UnityCancellationToken uct = default)
	{
		SteamNetworkingUtils.InitRelayNetworkAccess();

		bool requestRetrieved = false;
		ContentOption<SteamRelayNetworkStatus_t> result = default;

		void OnRelayNetworkStarted(SteamRelayNetworkStatus_t param)
		{
			requestRetrieved = true;
			result.Result = param;
		}

		using Callback<SteamRelayNetworkStatus_t> callback = Callback<SteamRelayNetworkStatus_t>.Create(OnRelayNetworkStarted);
		while (requestRetrieved == false && !uct.IsCancellationRequested())
		{
			await Task.Yield();
		}

		if (uct.IsCancellationRequested())
		{
			return ContentOption<SteamRelayNetworkStatus_t>.ReturnFailure();
		}

		return result;
	}

	public static async Task<ContentOption<SteamNetConnectionStatusChangedCallback_t>> ConnectP2P(CSteamID connectTo, SteamNetworkingConfigValue_t[] pOptions,
		UnityCancellationToken uct = default)
	{
		SteamNetworkingIdentity sm = new SteamNetworkingIdentity();
		sm.SetSteamID(connectTo);
		HSteamNetConnection connection = SteamNetworkingSockets.ConnectP2P(ref sm, 0, 0, pOptions);

		bool requestRetrieved = false;
		ContentOption<SteamNetConnectionStatusChangedCallback_t> result = default;


		using var callback = Callback<SteamNetConnectionStatusChangedCallback_t>.Create(OnConnectionStatusChanged);
		while (requestRetrieved == false && !uct.IsCancellationRequested())
		{
			await Task.Yield();
		}

		if (uct.IsCancellationRequested())
		{
			return ContentOption<SteamNetConnectionStatusChangedCallback_t>.ReturnFailure();
		}

		return result;

		void OnConnectionStatusChanged(SteamNetConnectionStatusChangedCallback_t param)
		{
			requestRetrieved = true;
			result.Result = param;
		}
	}

	public static int GetChannelSteam(Channel channel)
	{
		return channel switch
		{
			Channel.NONE => -1,
			Channel.RELIABLE => Constants.k_nSteamNetworkingSend_Reliable,
			Channel.UNRELIABLE => Constants.k_nSteamNetworkingSend_Unreliable,
			_ => throw new ArgumentOutOfRangeException(nameof(channel), channel, null)
		};
	}
	
	public enum Channel : byte
	{
		NONE = 0,
		RELIABLE = 1,
		UNRELIABLE = 2
	}

	public static void SendMessageToSteamConnection(HSteamNetConnection connection, UnsafeMemoryWriter sendBuffer, Channel channel)
	{
		var channelSteam = GetChannelSteam(channel);
		if (channelSteam == -1)
		{
			Debug.LogError("Channel Error: Terminate");
			return;
		}

		var buffer = sendBuffer.GetBuffer();

		GCHandle pinnedArray = GCHandle.Alloc(buffer, GCHandleType.Pinned);
		IntPtr pointer = pinnedArray.AddrOfPinnedObject();

		EResult result = SteamNetworkingSockets.SendMessageToConnection(connection, pointer, (uint)sendBuffer.Length,
			channelSteam, out long _);
		if (result != EResult.k_EResultOK)
		{
			Debug.LogError($"Send issue: {result} {sendBuffer.Length}");
		}

		pinnedArray.Free();
	}


	public static string GetLobbyData(CSteamID lobbySteamID, string currentGameStateKey)
	{
		if (lobbySteamID == CSteamID.Nil)
		{
			Debug.LogError("lobbySteamID is null");
			return null;
		}

		var data = SteamMatchmaking.GetLobbyData(lobbySteamID, currentGameStateKey);
		return data;

	}
}