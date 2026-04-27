using TMPro;
using UnityEngine;

public class SupplyDropIntroItem : MonoBehaviour
{
    public TMP_Text text_title;
    public TMP_Text text_num;
    private void Reset()
    {
        text_title = transform.Find("text_title").GetComponent<TMP_Text>();
        text_num = transform.Find("text_num").GetComponent<TMP_Text>();
    }
}
