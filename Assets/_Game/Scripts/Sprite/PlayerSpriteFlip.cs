using UnityEngine;

[RequireComponent (typeof(InputHandler))]
public class PlayerSpriteFlip : MonoBehaviour
{
    private InputHandler _inputHandler;
    private float _invertedX = -1f;
    private float _normalX = 1f;

    private void Awake()
    {
        _inputHandler = GetComponent<InputHandler>();
    }

    private void Update()
    {
        if (_inputHandler.Horizontal > 0)
        {
            transform.localScale = new Vector3(_normalX, transform.localScale.y, transform.localScale.z);
        }
        else if (_inputHandler.Horizontal < 0)
        {
            transform.localScale = new Vector3(_invertedX, transform.localScale.y, transform.localScale.z);
        }
    }
}
