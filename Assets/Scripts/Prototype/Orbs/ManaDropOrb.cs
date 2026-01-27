using Prototype.GlobalManagers;
using UnityEngine;

[CreateAssetMenu(fileName = "ManaSlopOrb", menuName = "Scriptable Objects/ManaSlopOrb")]
public class ManaDropOrb : OrbData
{
	public int ManaToIncrease;


	public override void Activate()
	{
		PlayerManager.Instance.IncreaseMaxMana(ManaToIncrease);
	}
}