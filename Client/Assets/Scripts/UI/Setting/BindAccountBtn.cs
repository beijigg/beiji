using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BindAccountBtn : MonoBehaviour
{
    public Button btn;
    public GameObject rewardPanel;
    public TMP_Text rewardText;
    public Image p_icon;
    private void Reset()
    {
        btn = transform.Find("btn_green").GetComponent<Button>();
        rewardPanel = transform.Find("btn_green/Ani_Container/reward").gameObject;
        rewardText = transform.Find("btn_green/Ani_Container/reward/p_text_num").GetComponent<TMP_Text>();
        p_icon = transform.Find("btn_green/Ani_Container/reward/p_icon").GetComponent<Image>();
    }
}
