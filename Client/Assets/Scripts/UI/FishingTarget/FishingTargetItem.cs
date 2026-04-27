using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FishingTargetItem : MonoBehaviour
{
    public Image icon_target;
    public TMP_Text text_num;
    public TMP_Text text_name;
    public GameObject photo_nofound;
    public TMP_Text text_catch;
    public GameObject text_nofound;
    public void Init()
    {
        photo_nofound = transform.Find("photo_nofound").gameObject;
        icon_target = transform.Find("text_num/icon_target").GetComponent<Image>();
        text_num = transform.Find("text_num").GetComponent<TMP_Text>();
        text_name = transform.Find("info/text_name").GetComponent<TMP_Text>();
        text_catch = transform.Find("info/text_catch").GetComponent<TMP_Text>();
        text_nofound = transform.Find("info/text_nofound").gameObject;
    }
}
