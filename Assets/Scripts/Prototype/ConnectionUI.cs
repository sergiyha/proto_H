using FishNet.Managing;
using FishNet.Transporting;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class ConnectionUI : MonoBehaviour
{
	public Button HostButtonon;
	public Button ClientButton;
	public Button PasteId;
	public Button CopyId;
	public string _clientConnectTo;

	private LocalConnectionState _clientState = LocalConnectionState.Stopped;

	/// <summary>
	/// Current state of server socket.
	/// </summary>
	private LocalConnectionState _serverState = LocalConnectionState.Stopped;

	private NetworkManager _networkManager;

	private void Update()
	{
		var clipboardReady = _clientConnectTo.Length == 17;

		var hostStarted = (_serverState == LocalConnectionState.Started && _clientState == LocalConnectionState.Started);
		var clientStarted = _serverState == LocalConnectionState.Stopped && _clientState == LocalConnectionState.Started;
		//	Debug.LogError(hostStarted + " " + clientStarted + " " + clipboardReady);
		ClientButton.gameObject.SetActive(!(hostStarted || clientStarted) && clipboardReady);
		PasteId.gameObject.SetActive(!(hostStarted || clientStarted));
		HostButtonon.gameObject.SetActive(!clientStarted);
		CopyId.gameObject.SetActive(hostStarted);
	}

	public void StartHost()
	{
		if (_serverState == LocalConnectionState.Stopped && _clientState == LocalConnectionState.Stopped)
		{
			_networkManager.ServerManager.StartConnection();
			//_networkManager.TransportManager.Transport.SetClientAddress(SteamUser.GetSteamID().m_SteamID.ToString());
			_networkManager.ClientManager.StartConnection();
		}
		else
		{
			_networkManager.ServerManager.StopConnection(true);
		}
	}

	private void StartClient()
	{
		if (_clientState == LocalConnectionState.Stopped)
		{
			_networkManager.TransportManager.Transport.SetClientAddress(_clientConnectTo);
			_networkManager.ClientManager.StartConnection();
		}
	}

	private void CopySteamIdToBuffer()
	{
		var steamId = SteamUser.GetSteamID().m_SteamID;
		Clipboard = $"{steamId}";
	}

	private void PasteClipboard()
	{
		_clientConnectTo = Clipboard;
	}

	public void Start()
	{
		_networkManager = FindObjectOfType<NetworkManager>();
		CopyId.onClick.AddListener(CopySteamIdToBuffer);
		PasteId.onClick.AddListener(PasteClipboard);
		HostButtonon.onClick.AddListener(StartHost);
		ClientButton.onClick.AddListener(StartClient);
		_networkManager.ClientManager.OnClientConnectionState += OnClientConnectionState;
		_networkManager.ServerManager.OnServerConnectionState += OnServerConnectionState;
	}


	private void OnServerConnectionState(ServerConnectionStateArgs obj)
	{
		_serverState = obj.ConnectionState;
	}

	private void OnClientConnectionState(ClientConnectionStateArgs obj)
	{
		_clientState = obj.ConnectionState;
		if (_clientState == LocalConnectionState.Started)
		{
			Clipboard = "";
		}
	}


	public static string Clipboard
	{
		get => GUIUtility.systemCopyBuffer;
		set => GUIUtility.systemCopyBuffer = value;
	}
}