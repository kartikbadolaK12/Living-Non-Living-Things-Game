using UnityEngine;
using System.Collections;

public class SparkleEffect : MonoBehaviour
{
    public RectTransform sparkle;
    public float duration = 0.6f;

    // ⭐ OPTIONAL: assign center start point
    public RectTransform startPoint;

    public void Play(RectTransform target)
    {
        StopAllCoroutines();
        StartCoroutine(Move(target));
    }

    IEnumerator Move(RectTransform target)
    {
        // ⭐ START POSITION
        Vector3 start;

        if (startPoint != null)
            start = startPoint.position;
        else
            start = sparkle.position;

        Vector3 end = target.position;

        float time = 0;

        sparkle.gameObject.SetActive(true);
        sparkle.position = start;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            // ⭐ SMOOTH CURVE
            Vector3 mid = (start + end) / 2 + Vector3.up * 150f;

            Vector3 a = Vector3.Lerp(start, mid, t);
            Vector3 b = Vector3.Lerp(mid, end, t);

            sparkle.position = Vector3.Lerp(a, b, t);

            // ⭐ SCALE PULSE (JUICE)
            sparkle.localScale = Vector3.one * (1 + 0.2f * Mathf.Sin(t * Mathf.PI));

            yield return null;
        }

        sparkle.position = end;

        yield return new WaitForSeconds(0.1f);
        sparkle.gameObject.SetActive(false);
    }
}