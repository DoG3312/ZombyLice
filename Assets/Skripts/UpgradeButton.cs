using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour
{
    [SerializeField] Image icon;
    private UpgradeData ubgreatData;
    [SerializeField] Text descriptionText;

    public void Set(UpgradeData ubgreatData)
    {
        this.ubgreatData = ubgreatData;
        icon.sprite = ubgreatData.ikon;
    }

    public void Clean()
    {
        icon.sprite = null;
    }

    public void OnMouseOver()
    {
        if (ubgreatData != null && descriptionText != null)
        {
            descriptionText.text = ubgreatData.Description;
        }
    }
}
