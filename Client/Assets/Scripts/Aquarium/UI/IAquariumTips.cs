
using System;

public interface IAquariumTips
{
    void SetData(AquariumSlot aquariumSlot);
    bool UpdateBar(DateTime dateTime);
    void SetActive(bool value);
}
