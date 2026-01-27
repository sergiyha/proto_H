using UnityEngine;
using UnityEngine.InputSystem;

public class HelpUi : MonoBehaviour
{
	private InputAction _disableMouseAction;
	private bool _showed = false;

	[SerializeField]private GameObject _helpUI;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		_disableMouseAction = InputSystem.actions.FindAction("DisableMouse");
	}

	public void Update()
	{
		CheckTheMouse();
	}

	public void CheckTheMouse()
	{
		if (_disableMouseAction.WasPressedThisFrame())
		{
			_showed = !_showed;
			if (_showed)
			{
				_helpUI.SetActive(false);
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
			}
			else
			{
				_helpUI.SetActive(true);

				Cursor.lockState = CursorLockMode.Confined;
				Cursor.visible = true;
			}
		}
	}

}