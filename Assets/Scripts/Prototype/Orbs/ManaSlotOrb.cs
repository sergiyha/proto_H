using Prototype.GlobalManagers;
using UnityEngine;

[CreateAssetMenu(fileName = "ManaSlopOrb", menuName = "Scriptable Objects/ManaSlopOrb")]
public class ManaSlotOrb : OrbData
{
	public int ManaToIncrease;


	public override void Activate()
	{
		PlayerManager.Instance.IncreaseMaxMana(ManaToIncrease);
	}
}