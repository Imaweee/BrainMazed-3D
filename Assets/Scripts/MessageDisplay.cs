using System.Collections;
using TMPro;
using UnityEngine;

public class MessageDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;

    private Coroutine hideRoutine;

    public bool HasText => messageText != null;

    private void Awake()
    {
        if (messageText == null) messageText = GetComponent<TMP_Text>();
        if (messageText != null) messageText.text = "";
    }

    // seconds <= 0 keeps the message on screen until Clear() is called.
    public void Show(string message, float seconds)
    {
        if (messageText == null) return;

        if (hideRoutine != null)
        {
            StopCoroutine(hideRoutine);
            hideRoutine = null;
        }

        messageText.text = message;

        if (seconds > 0f) hideRoutine = StartCoroutine(HideAfter(seconds));
    }

    public void Clear()
    {
        if (messageText == null) return;

        if (hideRoutine != null)
        {
            StopCoroutine(hideRoutine);
            hideRoutine = null;
        }

        messageText.text = "";
    }

    private IEnumerator HideAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        messageText.text = "";
        hideRoutine = null;
    }
}