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
        Transform[] all = GetComponentsInChildren<Transform>(true);

        armL = FindLimb(all, "arm", true);
        armR = FindLimb(all, "arm", false);
        legL = FindLimb(all, "leg", true);
        legR = FindLimb(all, "leg", false);

        if (armL == null || armR == null || legL == null || legR == null)
        {
            string names = "";
            foreach (Transform t in all)
            {
                if (t != transform) names += t.name + ", ";
            }

            Debug.LogWarning("FallPose: could not find all four limbs under " + name +
                ". Children found: " + names, this);
        }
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

    // Matches names like ArmL_Pivot, ArmL, Arm_Left, LeftArm, Right Leg.
    // A name containing "pivot" wins over a plain mesh name.
    private Transform FindLimb(Transform[] all, string limb, bool left)
    {
        Transform best = null;
        int bestScore = 0;

        foreach (Transform t in all)
        {
            if (t == transform) continue;

            string n = t.name.ToLowerInvariant();
            if (!n.Contains(limb)) continue;

            string rest = n.Replace(limb, "");
            bool isLeft = rest.Contains("left") || rest.StartsWith("l") || rest.Contains("_l");
            bool isRight = rest.Contains("right") || rest.StartsWith("r") || rest.Contains("_r");

            if (left && (!isLeft || isRight)) continue;
            if (!left && (!isRight || isLeft)) continue;

            int score = n.Contains("pivot") ? 2 : 1;
            if (score > bestScore)
            {
                best = t;
                bestScore = score;
            }
        }

        return best;
    }
}