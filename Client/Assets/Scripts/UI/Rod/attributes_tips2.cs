using UnityEngine;

public class attributes_tips2 : MonoBehaviour
{
    public AttributeTips tips;
    private void Awake()
    {
        tips = transform.Find("GameObject/attribute").GetComponent<AttributeTips>();
    }
}
