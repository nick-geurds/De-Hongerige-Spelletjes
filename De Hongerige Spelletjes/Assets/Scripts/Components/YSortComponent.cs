using UnityEngine;

public class YSortComponent : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    void Update()
    {
        _spriteRenderer.sortingOrder = Mathf.RoundToInt(-transform.position.y * 100); // * 100 omdat anders die niet hele ints pakte. elke stap is namelijk maar .5 (of iets in die richting)
    }
}
