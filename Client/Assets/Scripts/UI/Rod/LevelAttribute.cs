using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelAttribute : MonoBehaviour
{
    public Image icon;
    public TMP_Text value;
    public Button button;
    private void Reset()
    {
        icon = transform.Find("text_num/icon").GetComponent<Image>();
        value = transform.Find("text_num").GetComponent<TMP_Text>();
        button = transform.Find("text_num/icon").GetComponent<Button>();

    }
}
