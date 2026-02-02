using UnityEngine;
using UnityEngine.UI;

public class BossUI : MonoBehaviour
{
    public static BossUI Instance;

    [SerializeField] private Slider hpSlider;
    [SerializeField] private GameObject root;

    private void Awake()
    {
        Instance = this;
        root.SetActive(false);
    }

    public void Show(int current, int max)
    {
        root.SetActive(true);
        UpdateHP(current, max);
    }

    public void Hide()
    {
        root.SetActive(false);
    }

    public void UpdateHP(int current, int max)
    {
        hpSlider.value = (float)current / max;
    }
}
