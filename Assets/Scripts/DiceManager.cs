using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class DiceManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody diceBody;
    [SerializeField] private Transform diceSpawnPoint;
    [SerializeField] private InputActionReference rollAction;

    [Header("Roll Settings")]
    [SerializeField] private float throwSpeed = 2f;
    [SerializeField] private float spinSpeed = 15f;
    [SerializeField] private float settleTime = 0.6f;
    [SerializeField] private float maxRollTime = 8f;
    [SerializeField] private float fallLimitY = -3f;

    [Header("State (read-only at runtime)")]
    [SerializeField] private bool canRoll = true;
    [SerializeField] private bool isRolling;
    [SerializeField] private int lastResult;

    // Order matches the directions array: up, down, right, left, forward, back
    private static readonly int[] FaceValues = { 1, 6, 3, 4, 2, 5 };

    public event System.Action OnRollStarted;
    public event System.Action<int> OnDiceRolled;

    public bool CanRoll
    {
        get => canRoll;
        set => canRoll = value;
    }

    public bool IsRolling => isRolling;
    public int LastResult => lastResult;

    private void OnEnable()
    {
        if (rollAction != null) rollAction.action.Enable();
    }

    private void Update()
    {
        if (rollAction != null && rollAction.action.WasPressedThisFrame())
            RollDice();
    }

    public void RollDice()
    {
        if (!canRoll || isRolling) return;
        StartCoroutine(RollRoutine());
    }

    private IEnumerator RollRoutine()
    {
        isRolling = true;
        lastResult = 0;
        OnRollStarted?.Invoke();

        ThrowDice();

        float elapsed = 0f;
        float stillTime = 0f;

        while (true)
        {
            yield return null;
            elapsed += Time.deltaTime;

            bool fellOut = diceBody.position.y < fallLimitY;
            bool timedOut = elapsed > maxRollTime;
            if (fellOut || timedOut)
            {
                ThrowDice();
                elapsed = 0f;
                stillTime = 0f;
                continue;
            }

            bool still =
                diceBody.linearVelocity.sqrMagnitude < 0.0025f &&
                diceBody.angularVelocity.sqrMagnitude < 0.0025f;

            stillTime = still ? stillTime + Time.deltaTime : 0f;

            if (stillTime >= settleTime)
            {
                if (TryReadTopFace(out int value))
                {
                    lastResult = value;
                    break;
                }

                // Dice is leaning on a wall or another face: give it a small kick.
                NudgeDice();
                stillTime = 0f;
            }
        }

        isRolling = false;
        Debug.Log("Dice result: " + lastResult);
        OnDiceRolled?.Invoke(lastResult);
    }

    private void ThrowDice()
    {
        Vector3 position = diceSpawnPoint.position +
            new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));

        diceBody.transform.SetPositionAndRotation(position, Random.rotation);
        diceBody.WakeUp();

        diceBody.linearVelocity = new Vector3(
            Random.Range(-throwSpeed, throwSpeed),
            Random.Range(0f, throwSpeed),
            Random.Range(-throwSpeed, throwSpeed));

        diceBody.angularVelocity =
            Random.onUnitSphere * Random.Range(spinSpeed * 0.7f, spinSpeed);
    }

    private void NudgeDice()
    {
        diceBody.AddForce(
            new Vector3(Random.Range(-1f, 1f), 4f, Random.Range(-1f, 1f)),
            ForceMode.Impulse);
        diceBody.AddTorque(Random.onUnitSphere * 5f, ForceMode.Impulse);
    }

    private bool TryReadTopFace(out int value)
    {
        Transform t = diceBody.transform;
        Vector3[] directions =
        {
            t.up, -t.up, t.right, -t.right, t.forward, -t.forward
        };

        int best = 0;
        float bestDot = -1f;

        for (int i = 0; i < directions.Length; i++)
        {
            float dot = Vector3.Dot(directions[i], Vector3.up);
            if (dot > bestDot)
            {
                bestDot = dot;
                best = i;
            }
        }

        value = FaceValues[best];
        return bestDot >= 0.95f;
    }
}