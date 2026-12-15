using UnityEngine;
using System.Collections;

public class AbleToFight : MonoBehaviour
{
    public bool isPlayer;
    public bool isChasing;
    public bool inBattle { get; private set; }

    private MovementComponent movement;
    private TargetingComponent targeting;
    private SinWaveAnimation walkAnimation;
    public bool spriteFacesRight = true;
    private SpriteRenderer sprite;

    private void Awake()
    {
        movement = GetComponent<MovementComponent>();
        targeting = GetComponent<TargetingComponent>();
        walkAnimation = GetComponentInChildren<SinWaveAnimation>();
        sprite = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        AbleToFight otherFighter = other.GetComponentInParent<AbleToFight>();
        if (otherFighter == null || otherFighter == this) return;

        BattleManager.instance.StartBattle(this, otherFighter);
    }

    // Hook this up in the inspector (see below)
    public void StartChasing(CharacterBase target)
    {
        isChasing = true;
    }

    public void SetBattle(bool value)
    {
        inBattle = value;

        if (value)
        {
            // Stop the running coroutines first, since disabling a script alone doesn't stop them
            if (movement != null) { movement.StopAllCoroutines(); movement.enabled = false; }
            if (targeting != null) targeting.enabled = false;
            if (walkAnimation != null) walkAnimation.ToggleAnimation(false);
        }
        else
        {
            isChasing = false;
            if (movement != null) movement.enabled = true;
            if (targeting != null) targeting.enabled = true;
            if (walkAnimation != null) walkAnimation.ToggleAnimation(true);
        }
    }
    public void Face(bool faceRight)
    {
        if (sprite != null)
            sprite.flipX = (faceRight != spriteFacesRight);
    }

    public void MoveTo(Vector3 target, float duration)
    {
        StopCoroutine("SlideRoutine");
        StartCoroutine(SlideRoutine(target, duration));
    }

    private IEnumerator SlideRoutine(Vector3 target, float duration)
    {
        Vector3 start = transform.position;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            transform.position = Vector3.Lerp(start, target, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        transform.position = target;
    }
}