using UnityEngine;

public class RepairKitPickup : MonoBehaviour
{
    private int RepairValue = 2;
    private void Awake()
    {
        RepairValue = RepairValue + OptionsController.Instance.GetDifficultyLevel();
    }
    public int GetRepairValue()
    {
        return RepairValue;
    }
    public void SelfDestroy()
    {
        Destroy(gameObject);
    }
}
