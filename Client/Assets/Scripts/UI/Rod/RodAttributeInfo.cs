using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RodAttributeInfo : MonoBehaviour
{
    public Image icon;
    public TMP_Text text_name;
    public TMP_Text text_num;
    public GameObject arrow;
    public TMP_Text text_after;
    public Button btn;

    private void Reset()
    {
        icon = transform.Find("icon").GetComponent<Image>();
        btn = icon.GetComponent<Button>();
        text_name = transform.Find("text_attribute").GetComponent<TMP_Text>();
        text_num = transform.Find("num/text_num").GetComponent<TMP_Text>();
        arrow = transform.Find("num/arrow")?.gameObject;
        text_after = transform.Find("num/text_after")?.GetComponent<TMP_Text>();
    }
}
