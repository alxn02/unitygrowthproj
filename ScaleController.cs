// ScaleController.cs
// alan frias
// this script makes the cube smoothly grow and shrink over time.
// it reverses direction every few seconds using a timer and scaleSign.

using UnityEngine;

public class ScaleController : MonoBehaviour
{
    public float scaleSpeed = 1f;     // how fast the cube scales
    public float duration = 2f;       // how long before switching direction
    private float timer = 0f;
    private int scaleSign = 1;

    void Update()
    {
        // update the timer
        timer += Time.deltaTime;

        // change size smoothly
        Vector3 newScale = transform.localScale + Vector3.one * scaleSpeed * scaleSign * Time.deltaTime;

        // prevent negative scale (to stop flipping)
        if (newScale.x > 0.1f && newScale.x < 5f)
            transform.localScale = newScale;

        // after 2 seconds, reverse direction
        if (timer >= duration)
        {
            scaleSign *= -1;
            timer = 0f;
        }
    }
}
