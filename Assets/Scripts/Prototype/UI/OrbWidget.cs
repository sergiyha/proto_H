using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OrbWidget : MonoBehaviour
{
	public TMP_Text OrbName;
	public Image OrbView;
	public TMP_Text OrbDescription;

	private void InitView(OrbData orbData)
	{
		OrbName.text = orbData.OrbName;
		OrbView.sprite = orbData.Sprite;
		OrbDescription.text = orbData.Description;
	}

	public void SetOrb(OrbData orbData = null)
	{
		gameObject.SetActive(orbData != null);
		if (orbData)
			InitView(orbData);
	}
}