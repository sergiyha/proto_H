using System;
using System.Collections.Generic;
using FishNet;
using FishNet.Transporting;
using PrimeTween;
using Prototype.GlobalManagers;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIManager : MonoSceneManager<UIManager>
{
	public OrbWidget _orbLayer;
	public UserOrbsWidget[] _userOrbs;
	public TMP_Text _Text;
	public RectTransform AimRect;
	public RectTransform CanvasRect;
	public Image _health;
	public TMP_Text _textHealth;
	public TMP_Text _spellsCount;
	public TMP_Text _damage;


	public void Update()
	{
		UpdateAim();
		UpdateHealth();
		UpdateSpells();
	}

	private void OnClientConnected(ClientConnectionStateArgs connected)
	{
		if (connected.ConnectionState == LocalConnectionState.Stopped)
		{
			Cursor.lockState = CursorLockMode.Confined;
			Cursor.visible = true;
		}
	}


	public void Start()
	{
		InstanceFinder.ClientManager.OnClientConnectionState += OnClientConnected;
	}

	private List<Tween> _dammageTweens = new List<Tween>();

	public void ShowDamage(Vector3 position, int damage)
	{
		var newDamage = Instantiate(_damage, CanvasRect);
		newDamage.text = damage + "";
		newDamage.gameObject.SetActive(true);
		var tween = Tween.Custom(0f, 1f, 2f, (value) =>
		{
			var neePos = Vector3.Lerp(position, position + Vector3.up * 3, value);
			Vector2 screenPos = CameraManager.Instance.Camera.WorldToScreenPoint(neePos);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(
				CanvasRect,
				screenPos,
				null, // camera is null for Overlay
				out Vector2 canvasLocalPos
			);
			newDamage.rectTransform.localPosition = canvasLocalPos;
		});
		tween.OnComplete(() =>
		{
			Destroy(newDamage.gameObject);
			_dammageTweens.Remove(tween);
		});
		_dammageTweens.Add(tween);
	}


	public override void OnDestroy()
	{
		if (InstanceFinder.ClientManager)
			InstanceFinder.ClientManager.OnClientConnectionState -= OnClientConnected;
		foreach (var tween in _dammageTweens)
		{
			tween.Stop();
		}

		base.OnDestroy();
	}

	private void UpdateSpells()
	{
		if (!PlayerManager.Instance.MainPlayer) return;
		var health = PlayerManager.Instance.MainPlayer.Health;
		_textHealth.text = $"{health}/{20}";
		_health.fillAmount = health / 20f;
	}

	private void UpdateHealth()
	{
		_spellsCount.text = $"{PlayerManager.Instance.SpellsCount}/{30}";
	}


	private void UpdateAim()
	{
		AimRect.gameObject.SetActive(PlayerManager.Instance.Focused);
		if (PlayerManager.Instance.Focused)
		{
			var aimWorldSpacePosition = PlayerManager.Instance.FocusedPlayer.transform.position + new Vector3(0, 1.2f, 0f);
			Vector2 screenPos = CameraManager.Instance.Camera.WorldToScreenPoint(aimWorldSpacePosition);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(
				CanvasRect,
				screenPos,
				null, // camera is null for Overlay
				out Vector2 canvasLocalPos
			);
			AimRect.localPosition = canvasLocalPos;
		}
	}

	public override void OnAfterInit()
	{
		PlayerManager.Instance.OnManaChanged += OnManaChanged;
		PlayerManager.Instance.OnRemoveSpell += OnRemoveSpell;
		PlayerManager.Instance.OnCastSpell += OnCastSpell;
		PlayerManager.Instance.OnAddSpell += OnAddSpell;
	}


	private void OnCastSpell(int slot, int usagesLeft = -1)
	{
		var slotData = _userOrbs[slot];
		var spellCastSpeed = slotData.OrbData.AfterCastTime;
		for (int i = 0; i < _userOrbs.Length; i++)
		{
			var orb = _userOrbs[i];
			if (i == slot)
			{
				orb.OnThisSpellUsed(usagesLeft);
			}

			orb.OnSomeSpellUsed(spellCastSpeed);
		}
	}

	private void OnRemoveSpell(int slot)
	{
		_userOrbs[slot].RemoveSpell();
	}

	private void OnAddSpell(int slot, OrbData orbData)
	{
		_userOrbs[slot].AddSpell(orbData);
	}


	private void OnManaChanged(int currentMana, int maxMana)
	{
		_Text.text = $"{currentMana}/{maxMana}";
		foreach (var orb in _userOrbs)
		{
			orb.ApplyManaChange(currentMana);
		}
	}

	public void SetActiveOrbWidget(OrbData orbData = null)
	{
		_orbLayer.SetOrb(orbData);
	}
}