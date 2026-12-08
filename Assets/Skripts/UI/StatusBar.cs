using UnityEngine;
using UnityEngine.UI;

public class StatusBar : MonoBehaviour
{
    [SerializeField] Transform XPbar;
    [SerializeField] Image helsBar;

    private void Awake()
    {
        helsBar = GetComponent<Image>();
    }
    public void SetState(int curent, int max)
    {
        if (max <= 0) { return; }
        helsBar.fillAmount = (float)curent / (float)max;
    }
    public void XPSetState(float XP, float MaxXP)
    {
        float state = MaxXP > 0f ? XP / MaxXP : 0f;
        if (state < 0f) { state = 0f; }
        XPbar.transform.localScale = new Vector3(state, 1f, 1f);
    }
}
