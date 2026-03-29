using UnityEngine;

public class InputHandler : MonoBehaviour
{
    public float Horizontal { get; private set; }
    public bool Jump { get; set; } = false;

    public void SetHorizontal(float value)
    {
        Horizontal = value;
    }

    public void SetJump(bool value)
    {
        Jump = value;
    }
}
