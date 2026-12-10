using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Speech bubble above a character's head (look: Resources/SpeechBubble.prefab). NPC.cs adds it.
public class SpeechBubble : MonoBehaviour
{
    public float showTime = 3.5f;
    public float popTime = 0.12f;
    public float maxWidth = 700f;      // text wraps after this width

    private GameObject bubble;
    private RectTransform box;
    private TextMeshProUGUI text;
    private Vector3 fullSize;
    private List<string> currentLines;
    private int lineNumber;
    private SpriteRenderer body;

    // shows the next line (loops back to the first)
    // a line can end with a voice sound, like "Go away. #hmph": the #hmph isn't shown, it's handed back
    public string ShowNext(List<string> lines)
    {
        if (lines != currentLines)
        {
            currentLines = lines;
            lineNumber = 0;
        }
        string line = lines[lineNumber];
        lineNumber = (lineNumber + 1) % lines.Count;

        string sound = "";
        int tag = line.LastIndexOf(" #");
        if (tag >= 0)
        {
            sound = line.Substring(tag + 2).Trim();
            line = line.Substring(0, tag);
        }
        Show(line);
        return sound;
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
        if (bubble == null || !bubble.activeSelf) return;
        if (body == null) body = GetComponent<SpriteRenderer>();
        bubble.transform.position = new Vector3(body.bounds.center.x, body.bounds.max.y + 0.05f, 0);
    }

    private void OnDestroy()
    {
        if (bubble != null) Destroy(bubble);
    }
}
