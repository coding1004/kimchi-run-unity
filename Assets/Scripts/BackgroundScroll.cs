using UnityEngine;

public class BackgroundScroll : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("How Fast should the texture scroll?")]
    [SerializeField] private float scrollSpeed;

    [Header("References")]
    [SerializeField] private MeshRenderer meshRenderer;
    
    void Update()
    {
        meshRenderer.material.mainTextureOffset += new Vector2(scrollSpeed * GameManager.Instance.CalculateGameSpeed() / 20 * Time.deltaTime, 0);
    }
}
