using UnityEngine;

public class RotationConstrain : MonoBehaviour
{
    public Vector3 _forward;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _forward = transform.forward;
    }

    // Update is called once per frame
    void Update()
    {
        transform.forward = _forward;
    }

    [ContextMenu("Grab forward")]
    private void GrabForward()
    {
        _forward = transform.forward;
    }

}
