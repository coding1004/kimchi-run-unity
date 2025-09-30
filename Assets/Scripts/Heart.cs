using UnityEngine;

public class Heart : MonoBehaviour
{
    [SerializeField] private Sprite onHeart;
    [SerializeField] private Sprite offHeart;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private int liveNumber;
    
    void Update()
    {
        if (GameManager.Instance.lives >= liveNumber)
        {
            spriteRenderer.sprite = onHeart;
        }
        else
        {
            spriteRenderer.sprite = offHeart;
        }
    }
}
