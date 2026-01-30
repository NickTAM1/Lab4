using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TopPlayerScreen : MonoBehaviour
{
    public ScrollRect scrollRect;
    public RectTransform content;
    public float itemHeight = 200f;

    private List<RectTransform> items = new List<RectTransform>();

    void Start()
    {
        scrollRect = GetComponent<ScrollRect>();
        foreach (Transform child in content)
            items.Add(child.GetComponent<RectTransform>());
    }

    void Update()
    {
        if (scrollRect.verticalNormalizedPosition <= 0f)
        {
            RectTransform first = items[0];
            items.RemoveAt(0);
            items.Add(first);

            first.anchoredPosition += Vector2.up * itemHeight * items.Count;
        }

        if (scrollRect.verticalNormalizedPosition >= 1f)
        {
            RectTransform last = items[items.Count - 1];
            items.RemoveAt(items.Count - 1);
            items.Insert(0, last);

            last.anchoredPosition -= Vector2.up * itemHeight * items.Count;
        }
    }
}


