using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class MovementComponent : MonoBehaviour, ICharacterSetup
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private Vector2 nextPosInterval = new Vector2(0.5f, 1.2f); // min en max
    private BoxCollider2D wanderingArea;
    private bool isChasing = false;
    private bool isMoving = false;

    float minX;
    float maxY;

    private Coroutine coroutine;

    public UnityEvent<bool> startedMoving;


    private void Start()
    {
        wanderingArea = CharacterManager.instance.wanderingArea;
        minX = (wanderingArea.size.x / 2) - wanderingArea.transform.position.x;
        maxY = (wanderingArea.size.y / 2) + wanderingArea.transform.position.y;
    }

    public void Setup(CharacterStats stats)
    {
        moveSpeed = stats.moveSpeed;
    }

    public Vector2 NextPosition()
    {
        float randomX = Random.Range(-minX,minX);
        float randomY = Random.Range(-maxY, maxY);

        return new Vector2(randomX, randomY);
    }

    private void Update()
    {
        if (!isMoving && !isChasing)
        {
            coroutine =  StartCoroutine(Wander());
        }
    }

    public void SetTarget(CharacterBase target)
    {
        StopAllCoroutines();
        coroutine = StartCoroutine(MoveToTarget(target));
    }

    IEnumerator MoveToTarget(CharacterBase target)
    {
        Debug.Log("move to target called");
        isChasing = true;
        startedMoving?.Invoke(true);

        while (Mathf.Abs(Vector3.Distance(transform.position, target.transform.position)) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target.transform.position, moveSpeed * 1.6f * Time.deltaTime);
            yield return null;
        }
    }

    IEnumerator Wander()
    {
        isMoving = true;
        startedMoving?.Invoke(true);


        Vector2 newPos = NextPosition();

        while(Mathf.Abs(Vector3.Distance(transform.position, newPos)) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, newPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

        float timeToWait = Random.Range(nextPosInterval.x, nextPosInterval.y);
        startedMoving?.Invoke(false);

        yield return new WaitForSeconds(timeToWait);

        isMoving = false;

    }
}
