using UnityEngine;

public class TapHandler : MonoBehaviour
{
    void OnMouseDown()
    {
        HouseInfo info = GetComponent<HouseInfo>();
        UIManager.Instance.OpenHousePopup(info);
    }
}
