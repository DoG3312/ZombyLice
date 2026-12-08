using UnityEngine;
using UnityEngine.Serialization;
using TMPro;

public class KillCounter : MonoBehaviour
{
    [FormerlySerializedAs("Kills")]
    [SerializeField] private int kills;
    [SerializeField] private TMP_Text killsText;


    public int GetKills => kills;

    public void AddKills()
    {
        kills++;
        KillsTextRender();
    }
    public void KillsTextRender()
    {
        killsText.text = kills.ToString();
    }
}
