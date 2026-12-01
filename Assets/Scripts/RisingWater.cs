
using UnityEngine;

public class RisingWater : MonoBehaviour
{
    [Header("Pengaturan Kenaikan Air")]
    public const float MaximumCenterHeight = 75.5f;
    public float riseSpeed = 0.25f;
    public bool isRising = true;

    void Update()
    {
        if (!isRising)
            return;

        Vector3 position = transform.position;
        position.y = Mathf.MoveTowards(position.y, MaximumCenterHeight, riseSpeed * Time.deltaTime);
        transform.position = position;
        if (position.y == MaximumCenterHeight)
            isRising = false;
    }
}
