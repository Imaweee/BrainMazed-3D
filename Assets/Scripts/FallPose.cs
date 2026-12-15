using UnityEngine;

public class FallPose : MonoBehaviour
{
    [Header("Pose")]
    [SerializeField] private float armRaise = -150f;
    [SerializeField] private float armSwing = 25f;
    [SerializeField] private float legSwing = 30f;
    [SerializeField] private float flailSpeed = 14f;

    private Transform armL;
    private Transform armR;
    private Transform legL;
    private Transform legR;
    private bool falling;
    private float timer;

    public bool IsFalling => falling;

    private void Awake()
    {
        armL = FindByName("ArmL_Pivot");
        armR = FindByName("ArmR_Pivot");
        legL = FindByName("LegL_Pivot");
        legR = FindByName("LegR_Pivot");

        if (armL == null || armR == null || legL == null || legR == null)
            Debug.LogWarning("FallPose: could not find all of ArmL_Pivot, ArmR_Pivot, " +
                "LegL_Pivot, LegR_Pivot under " + name + ".", this);
    }

    public void SetFalling(bool value)
    {
        if (value == falling) return;

        falling = value;
        timer = 0f;

        if (!falling) ResetPose();
    }

    private void LateUpdate()
    {
        if (!falling) return;

        timer += Time.deltaTime;
        float wave = Mathf.Sin(timer * flailSpeed);

        if (armL != null) armL.localRotation = Quaternion.Euler(armRaise + wave * armSwing, 0f, 0f);
        if (armR != null) armR.localRotation = Quaternion.Euler(armRaise - wave * armSwing, 0f, 0f);
        if (legL != null) legL.localRotation = Quaternion.Euler(wave * legSwing, 0f, 0f);
        if (legR != null) legR.localRotation = Quaternion.Euler(-wave * legSwing, 0f, 0f);
    }

    private void ResetPose()
    {
        if (armL != null) armL.localRotation = Quaternion.identity;
        if (armR != null) armR.localRotation = Quaternion.identity;
        if (legL != null) legL.localRotation = Quaternion.identity;
        if (legR != null) legR.localRotation = Quaternion.identity;
    }

    private Transform FindByName(string objectName)
    {
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (child.name == objectName) return child;
        }

        return null;
    }
}