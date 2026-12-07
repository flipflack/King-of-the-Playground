using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Little speech bubble that pops up above a character's head.
// The bubble itself is a prefab: Assets/Resources/SpeechBubble.prefab
// (edit the look there). NPC.cs adds this script to characters by itself.
public class SpeechBubble : MonoBehaviour
{
    public float showTime = 3.5f;      // how long the bubble stays up
    public float popTime = 0.12f;      // how long the pop takes
    public float maxWidth = 700f;      // text wraps after this width

    private GameObject bubble;
    private RectTransform box;
    private TextMeshProUGUI text;
    private Vector3 fullSize;
    private List<string> currentLines;
    private int lineNumber;
    private SpriteRenderer body;

    // shows the next line from the list (goes back to the first one at the end)
    public void ShowNext(List<string> lines)
    {
        if (lines != currentLines)
        {
            currentLines = lines;
            lineNumber = 0;
        }
        Show(lines[lineNumber]);
        lineNumber = (lineNumber + 1) % lines.Count;
    }

    public void Show(string message)
    {
        if (bubble == null)
        {
            bubble = Instantiate(Resources.Load<GameObject>("SpeechBubble"));
            box = bubble.transform.Find("Bubble") as RectTransform;
            text = bubble.GetComponentInChildren<TextMeshProUGUI>();
            fullSize = bubble.transform.localScale;
        }

        // make the box fit the text
        text.text = message;
        Vector2 textSize = text.GetPreferredValues(message, maxWidth, 0);
        box.sizeDelta = new Vector2(Mathf.Min(textSize.x, maxWidth) + 100, textSize.y + 56);

        bubble.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(Pop());
    }

    public void Hide()
    {
        StopAllCoroutines();
        if (bubble != null) bubble.SetActive(false);
    }

    private IEnumerator Pop()
    {
        // grow from 60% to full size
        for (float t = 0; t < popTime; t += Time.deltaTime)
        {
            bubble.transform.localScale = fullSize * Mathf.Lerp(0.6f, 1f, t / popTime);
            yield return null;
        }
        bubble.transform.localScale = fullSize;

        yield return new WaitForSeconds(showTime);
        bubble.SetActive(false);
    }

    private void LateUpdate()
    {
        // stay just above the character's head
        if (bubble == null || !bubble.activeSelf) return;
        if (body == null) body = GetComponent<SpriteRenderer>();
        bubble.transform.position = new Vector3(body.bounds.center.x, body.bounds.max.y + 0.05f, 0);
    }

    private void OnDestroy()
    {
        if (bubble != null) Destroy(bubble);
    }
}
