using System.Collections.Generic;
using UnityEngine;

public class TargetSystem : MonoBehaviour
{
    public static Monster CurrentTarget;

    private List<Monster> monsters = new List<Monster>();
    private int currentIndex = -1;

    private void Start()
    {
        RefreshMonsterList();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            CycleTarget();
        }
    }

    public void RefreshMonsterList()
    {
        Monster[] found = FindObjectsOfType<Monster>();
        monsters = new List<Monster>(found);

        if (monsters.Count == 0)
        {
            CurrentTarget = null;
            currentIndex = -1;
        }
    }
    private void CycleTarget()
    {
        if (monsters.Count == 0) return;

        currentIndex++;

        if (currentIndex >= monsters.Count)
            currentIndex = 0;

        SetTarget(monsters[currentIndex]);
    }


    public void SetTarget(Monster monster)
    {
        CurrentTarget = monster;
        CurrentTarget.SetHighlight(true);
        FindObjectOfType<TypingSystem>()?.UpdateWordFromTarget();

        Debug.Log("Targeting: " + monster.name);
    }

    public void RemoveMonster(Monster monster)
    {
        if (monsters.Contains(monster))
        {
            monsters.Remove(monster);

            if (monster == CurrentTarget)
            {
                CurrentTarget = null;
                currentIndex = -1;
                CycleTarget();
            }
        }
    }

}
