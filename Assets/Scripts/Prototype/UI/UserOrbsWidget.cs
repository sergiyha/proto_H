using System;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UserOrbsWidget : MonoBehaviour
{
	public OrbData OrbData;
	[SerializeField] private GameObject _activityObject;

	[SerializeField] private Image _spellImage;
	public Image _coldownUI;

	public TMP_Text ManaCost;
	public TMP_Text UsagesLeft;

	private Tween _cooldownTween;


	public void ApplyManaChange(int currentMana)
	{
		_activityObject.SetActive(OrbData == null || OrbData.MPCost > currentMana);
	}

	public void OnThisSpellUsed(int usagesLeft = -1)
	{
		UsagesLeft.text = (usagesLeft == -1) ? "\u221e" : $"{usagesLeft}";
	}

	public void OnSomeSpellUsed(float timeToCast)
	{
		_cooldownTween = Tween.Custom(1f, 0f, timeToCast, (value) => { _coldownUI.fillAmount = value; });
	}

	public void OnDestroy()
	{
		_cooldownTween.Stop();
	}

	public void AddSpell(OrbData orbData)
	{
		OrbData = orbData;
		_spellImage.enabled = true;
		_spellImage.sprite = OrbData.Sprite;
		UsagesLeft.text = (orbData.NumberOfUsages == -1) ? "\u221e" : $"{orbData.NumberOfUsages}";
		ManaCost.text = $"{orbData.MPCost}";
	}

	public void RemoveSpell()
	{
		OrbData = null;
		_spellImage.enabled = false;
		_spellImage.sprite = null;
	}
}