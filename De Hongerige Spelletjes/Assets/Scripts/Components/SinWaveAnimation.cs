using System.Collections;
using UnityEngine;

public class SinWaveAnimation : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float height;
    [SerializeField] private float maxRot;

    private Vector2 orgPos;

    public bool shouldAnimate = true;

    private Coroutine coroutine;

    private void Start()
    {
        orgPos = transform.localPosition;
        Debug.Log(orgPos.y);
    }

    public void Update()
    {
        if (!shouldAnimate) return;
        Debug.Log("pass trough");
        WalkAnimation();
        Wobble();
    }

    public void WalkAnimation()
    {
        float sin = Mathf.Sin(Time.time * speed);
        float normalizedSin = (sin + 1f) * 0.5f;
        transform.localPosition = new Vector2(orgPos.x, orgPos.y + (normalizedSin * height));
    }

    public void Wobble()
    {
        float sin = Mathf.Sin(Time.time * (speed / 2));
        float tilt = sin * maxRot;
        transform.localRotation = Quaternion.Euler(0, 0, tilt);
    }

    public void ToggleAnimation(bool value)
    {
        if (!value)
        {
            ReturnToOrg();
        }

        shouldAnimate = value;
    }

    public void ReturnToOrg()
    {
        if (coroutine != null)
        {
            StopAllCoroutines();
        }

        coroutine = StartCoroutine(ReturnToNullPosAndRot());
    }

    public IEnumerator ReturnToNullPosAndRot()
    {
        while (Mathf.Abs(Vector3.Distance(transform.localPosition, orgPos)) > 0.01f || transform.localRotation.z != 0)
        {
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, orgPos, speed);

            float newRot = Mathf.Lerp(transform.localRotation.z, 0, 0.3f);
            transform.localRotation = Quaternion.Euler(0, 0, newRot);
            yield return null;
        }
    }
}
