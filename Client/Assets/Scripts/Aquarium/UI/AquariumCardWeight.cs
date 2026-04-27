using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AquariumCardWeight : MonoBehaviour
{
    public Image icon;
    public TMP_Text text_level;
    private void Reset()
    {
        icon = transform.Find("icon").GetComponent<Image>();
        text_level = transform.Find("text_level").GetComponent<TMP_Text>();
    }
}
