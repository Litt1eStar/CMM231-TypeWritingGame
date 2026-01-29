using System.Collections.Generic;
using UnityEngine;

public class TargetSystem : MonoBehaviour
{
    public static Monster CurrentTarget;

    private List<Monster> monsters = new List<Monster>();
    private int currentIndex = -1;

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

        if (monsters.Count == 0)
        {
            ClearTarget();
            return;
        }

        currentIndex++;

        if (currentIndex >= monsters.Count)
            currentIndex = 0;

        SetTarget(monsters[currentIndex]);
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
