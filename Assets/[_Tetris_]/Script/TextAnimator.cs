using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TextAnimator : MonoBehaviour
{
    public float popInDuration = 0.3f;
    public float visibleDuration = 2f;
    public float popOutDuration = 0.3f;

    [Tooltip("If true, animation runs in random order; if false, runs line by line")]
    public bool useRandomOrder = false;

    private List<RectTransform> chars = new List<RectTransform>();

    private void OnEnable()
    {
        chars.Clear();
        foreach (Transform child in transform)
        {
            var tmp = child.GetComponent<TextMeshProUGUI>();
            if (tmp != null)
            {
                RectTransform rt = tmp.rectTransform;
                chars.Add(rt);
                rt.localScale = Vector3.zero;
                tmp.gameObject.SetActive(true);
                rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, 0);
                rt.localRotation = Quaternion.identity;
            }
        }

        StartCoroutine(AnimateChars());
    }

    IEnumerator AnimateChars()
    {
        List<RectTransform> order = new List<RectTransform>(chars);

        // Determine order for pop-in
        if (useRandomOrder)
            ShuffleList(order); // random order
        // else keep line by line (original order)

        foreach (var rt in order)
        {
            StartCoroutine(PopScale(rt, Vector3.zero, Vector3.one, popInDuration, false, true));
            yield return new WaitForSeconds(Random.Range(0.05f, 0.15f));
        }

        yield return new WaitForSeconds(visibleDuration);

        // Determine order for pop-out (same mode as pop-in)
        if (useRandomOrder)
            ShuffleList(order); // random again
        // else keep line by line

        foreach (var rt in order)
        {
            StartCoroutine(PopScale(rt, Vector3.one, Vector3.zero, popOutDuration, true, false));
            yield return new WaitForSeconds(Random.Range(0.05f, 0.15f));
        }
    }

    IEnumerator PopScale(RectTransform target, Vector3 from, Vector3 to, float duration, bool deactivateAfter = false, bool popIn = true)
    {
        float elapsed = 0f;
        float rotAmount = Random.Range(-10f, 10f);
        Quaternion originalRot = target.localRotation;
        float originalY = target.anchoredPosition.y;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            float scaleVal;

            if (popIn)
            {
                scaleVal = Mathf.LerpUnclamped(from.x, 1.2f, OvershootEaseOut(t));
                if (t > 0.8f)
                {
                    float bounceT = (t - 0.8f) / 0.2f;
                    scaleVal = Mathf.Lerp(scaleVal, to.x, bounceT);
                }
            }
            else
            {
                float revT = 1 - t;
                scaleVal = Mathf.LerpUnclamped(to.x, 1.2f, OvershootEaseOut(revT));
                if (t > 0.8f)
                {
                    float bounceT = (t - 0.8f) / 0.2f;
                    scaleVal = Mathf.Lerp(scaleVal, from.x, bounceT);
                }
            }

            target.localScale = Vector3.one * scaleVal;

            float rotZ = Mathf.Sin(t * Mathf.PI * 4) * rotAmount * (1 - t);
            target.localRotation = Quaternion.Euler(0, 0, rotZ);

            if (popIn)
            {
                float bounceY = Mathf.Sin(t * Mathf.PI) * 10f * (1 - t);
                target.anchoredPosition = new Vector2(target.anchoredPosition.x, originalY + bounceY);
            }
            else
            {
                target.anchoredPosition = new Vector2(target.anchoredPosition.x, originalY);
            }

            yield return null;
        }

        target.localScale = to;
        target.localRotation = originalRot;
        target.anchoredPosition = new Vector2(target.anchoredPosition.x, originalY);

        if (deactivateAfter)
            target.gameObject.SetActive(false);
    }

    float OvershootEaseOut(float t)
    {
        float s = 1.70158f;
        t = t - 1;
        return t * t * ((s + 1) * t + s) + 1;
    }

    void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rnd = Random.Range(i, list.Count);
            T temp = list[rnd];
            list[rnd] = list[i];
            list[i] = temp;
        }
    }
}
