using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public static BattleManager instance;
    public BattleCamera battleCamera;
    public float spacing = 1f;

    private void Awake() { instance = this; }

    public void StartBattle(AbleToFight a, AbleToFight b)
    {
        // Both characters fire OnTriggerEnter2D, so the second call gets ignored here
        if (a.inBattle || b.inBattle) return;
        Debug.Log($"Battle: {a.name} (isPlayer={a.isPlayer}) vs {b.name} (isPlayer={b.isPlayer}), camera = {(battleCamera == null ? "NONE" : battleCamera.name)}");

        a.SetBattle(true);
        b.SetBattle(true);

        // Who hits first?
        AbleToFight firstHitter;
        if (a.isChasing && !b.isChasing) firstHitter = a;
        else if (b.isChasing && !a.isChasing) firstHitter = b;
        else firstHitter = Random.value < 0.5f ? a : b;   // coin flip
        AbleToFight secondHitter = (firstHitter == a) ? b : a;

        // Fighting-game stance: same height, one left, one right, facing each other
        AbleToFight left = a.transform.position.x <= b.transform.position.x ? a : b;
        AbleToFight right = (left == a) ? b : a;

        Vector3 mid = (a.transform.position + b.transform.position) / 2f;

        left.MoveTo(new Vector3(mid.x - spacing / 2f, mid.y, left.transform.position.z), 0.3f);
        right.MoveTo(new Vector3(mid.x + spacing / 2f, mid.y, right.transform.position.z), 0.3f);

        left.Face(true);
        right.Face(false);

        // Camera only for fights involving the player
        if (a.isPlayer || b.isPlayer)
        {
            AbleToFight player = a.isPlayer ? a : b;
            AbleToFight npc = a.isPlayer ? b : a;
            battleCamera.StartBattle(player.transform, npc.transform);
        }

        Debug.Log(firstHitter.name + " hits first against " + secondHitter.name);
    }

    public void EndBattle(AbleToFight a, AbleToFight b)
    {
        a.SetBattle(false);
        b.SetBattle(false);

        if (a.isPlayer || b.isPlayer)
            battleCamera.EndBattle();
    }
}