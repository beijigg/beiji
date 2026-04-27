using asap.core;
using UnityEngine;

public class OutPlayVibration : MonoBehaviour
{
    public HapticTypes hapticTypes;
    private void OnEnable()
    {
        GContext.Publish(new VibrationData(hapticTypes));
    }
}
