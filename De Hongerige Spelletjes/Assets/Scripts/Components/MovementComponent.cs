using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class MovementComponent : MonoBehaviour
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
            float treshold = Random.Range(0f, 1f);

            if (treshold < 0.2f)
            {
                Debug.Log("TARGET SET");
                coroutine = StartCoroutine(SetTarget());
                return;
            }

            coroutine =  StartCoroutine(Wander());
        }
    }

    IEnumerator SetTarget()
    {
        CharacterBase target = CharacterManager.instance.GetRandomActivePlayer();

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
        Debug.Log("started wandering");
        isMoving = true;
        startedMoving?.Invoke(true);


        Vector2 newPos = NextPosition();
        Debug.Log("new pos : " + newPos);

        while(Mathf.Abs(Vector3.Distance(transform.position, newPos)) > 0.01f)
        {
            Debug.Log("distance ; " + Mathf.Abs(Vector3.Distance(transform.position, newPos)));
            transform.position = Vector3.MoveTowards(transform.position, newPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

        float timeToWait = Random.Range(nextPosInterval.x, nextPosInterval.y);
        startedMoving?.Invoke(false);

        yield return new WaitForSeconds(timeToWait);

        isMoving = false;

    }
}
