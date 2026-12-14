using UnityEngine;
using UnityEngine.Events;

public class TargetingComponent : MonoBehaviour, ICharacterSetup
{
    private float checkInterval;
    private float targetingThreshold;
    private float timer = 0.0f;
    private bool isTargeting = false;

    public UnityEvent<CharacterBase> target;

    public void Setup(CharacterStats stats)
    {
        targetingThreshold = stats.targetingThreshold;
        checkInterval = stats.checkInterval;
    }


    private void Update()
    {
        if (isTargeting) return;

        timer += Time.deltaTime;

        if (timer > checkInterval)
        {
            float randomFloat = Random.Range(0.0f, 1.0f);

            if (randomFloat < targetingThreshold)
            {
                target?.Invoke(CharacterManager.instance.GetRandomActivePlayer());
                isTargeting = true;
            }
            else
            {
                timer = 0.0f;
            }
        }
        
    }
}
