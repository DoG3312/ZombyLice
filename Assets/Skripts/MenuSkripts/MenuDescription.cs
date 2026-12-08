using UnityEngine;
using UnityEngine.UI;

public class MenuDescription : MonoBehaviour
{
    [SerializeField] Text descriptionText;
    public string discription;

    public void OnMouseOver()
    {
        if (discription != null) 
        {
            descriptionText.text = discription;
        }
    }
}
