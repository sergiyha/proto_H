using Prototype;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;


public abstract class OrbData : ScriptableObject
{
	public int Rarity;
	public Sprite Sprite;
	public string OrbName;
	public string Description;
	public float BeforeCastTime;
	public bool BlockMotionWhileCasting;

	public float AfterCastTime;
	public bool BlockMotionWhileUse;

	public int MPCost;
	public int NumberOfUsages = -1;
	public abstract void Activate(); 
}

public class OrbSpell
{
	public OrbSpell(OrbData orbData)
	{
		NumberOfUsages = orbData.NumberOfUsages;
		IsSpellInitialized = true;
		OrbData = orbData;
	}

	public bool IsSpellInitialized { get; private set; }
	public OrbData OrbData { get; private set; }

	public int NumberOfUsages;

	public void SetSpell(OrbData orbData)
	{
		NumberOfUsages = orbData.NumberOfUsages;
		IsSpellInitialized = true;
		OrbData = orbData;
	}

	public void ResetSpell()
	{
		NumberOfUsages = Consts.NOTOCCUPIED_SPELL_USAGES;
		IsSpellInitialized = false;
		OrbData = null;
	}
}