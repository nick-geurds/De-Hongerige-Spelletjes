using UnityEngine;
using UnityEngine.Rendering.Universal;   // PixelPerfectCamera

public class BattleCamera : MonoBehaviour
{
    public Transform Player;
    public Transform npc;

    public float padding = 2f;
    public float minZoom = 3f;          // smallest half-height shown, in world units
    public float smoothTime = 0.4f;
    public float verticalOffset = 0f;

    Camera cam;
    PixelPerfectCamera ppc;

    Vector3 defaultPosition;
    int defaultRefX, defaultRefY;
    float currentRefY;

    bool inBattle;
    Vector3 posVelocity;
    float refVelocity;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        ppc = GetComponent<PixelPerfectCamera>();

        if (ppc == null)
        {
            enabled = false;
            return;
        }

        defaultPosition = transform.position;
        defaultRefX = ppc.refResolutionX;
        defaultRefY = ppc.refResolutionY;
        currentRefY = defaultRefY;
    }

    public void StartBattle(Transform p, Transform n)
    {
        Player = p;
        npc = n;
        inBattle = true;
    }

    public void EndBattle()
    {
        inBattle = false;
    }

    private void LateUpdate()
    {
        Vector3 targetPos;
        float targetRefY;

        if (inBattle && Player != null && npc != null)
        {
            Vector3 mid = (Player.position + npc.position) / 2f;
            targetPos = new Vector3(mid.x, mid.y + verticalOffset, defaultPosition.z);

            float width = Mathf.Abs(Player.position.x - npc.position.x) + padding * 2f;
            float height = Mathf.Abs(Player.position.y - npc.position.y) + padding * 2f;

            // Visible height in world units needed to fit both
            float neededHeight = Mathf.Max(height, width / cam.aspect, minZoom * 2f);

            // Convert world units to reference-resolution pixels
            targetRefY = Mathf.Clamp(neededHeight * ppc.assetsPPU, 24f, defaultRefY);
        }
        else
        {
            targetPos = defaultPosition;
            targetRefY = defaultRefY;
        }

        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref posVelocity, smoothTime);

        currentRefY = Mathf.SmoothDamp(currentRefY, targetRefY, ref refVelocity, smoothTime);
        int refY = Mathf.RoundToInt(currentRefY);
        int refX = Mathf.RoundToInt(refY * (float)defaultRefX / defaultRefY);

        if (refY != ppc.refResolutionY)
        {
            ppc.refResolutionY = refY;
            ppc.refResolutionX = refX;
        }
    }
}