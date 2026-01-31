using System.Collections.Generic;
using UnityEngine;

public class TargetSystem : MonoBehaviour
{
    public static Monster CurrentTarget;

    private List<Monster> monsters = new List<Monster>();
    private int currentIndex = -1;
    private Transform player;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            CycleTarget();
        }
    }

    public void RegisterMonster(Monster monster)
    {
        if (!monsters.Contains(monster))
            monsters.Add(monster);
    }

    public void UnregisterMonster(Monster monster)
    {
        int removedIndex = monsters.IndexOf(monster);

        if (removedIndex == -1) return;

        monsters.RemoveAt(removedIndex);

        if (monster == CurrentTarget)
        {
            // adjust index so cycling continues smoothly
            if (removedIndex <= currentIndex)
                currentIndex--;

            CycleTarget();
        }
    }


    private void CycleTarget()
    {
        CleanList();

        if (monsters.Count == 0 || player == null)
        {
            ClearTarget();
            return;
        }

        Monster nearest = GetNearestMonster();

        if (nearest != null)
            SetTarget(nearest);
    }

    private Monster GetNearestMonster()
    {
        Monster nearest = null;
        float minDistance = float.MaxValue;

        foreach (Monster m in monsters)
        {
            if (m == null) continue;
            if (m == CurrentTarget) continue; // skip current target

            float dist = Vector2.Distance(player.position, m.transform.position);

            if (dist < minDistance)
            {
                minDistance = dist;
                nearest = m;
            }
        }

        // fallback if only one monster exists
        if (nearest == null && monsters.Count > 0)
            nearest = monsters[0];

        return nearest;
    }


    private void SetTarget(Monster newTarget)
    {
        if (CurrentTarget != null)
            CurrentTarget.SetHighlight(false);

        CurrentTarget = newTarget;

        if (CurrentTarget != null)
        {
            CurrentTarget.SetHighlight(true);
            //FindObjectOfType<TypingSystem>()?.UpdateWordFromTarget();
            Debug.Log("Targeting: " + newTarget.name);
        }
    }

    private void ClearTarget()
    {
        if (CurrentTarget != null)
            CurrentTarget.SetHighlight(false);

        CurrentTarget = null;
        currentIndex = -1;
    }

    private void CleanList()
    {
        monsters.RemoveAll(m => m == null);
    }

}
