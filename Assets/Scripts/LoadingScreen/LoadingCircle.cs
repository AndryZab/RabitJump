using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class LoadingStaticAnimate : MonoBehaviour
{
    [SerializeField] private float speed = 0.1f;
    private Image[] _images;

    private void OnEnable()
    {
        _images = GetComponentsInChildren<Image>();

        if (_images != null && _images.Length > 0)
        {
            StartCoroutine(StepAnimate());
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator StepAnimate()
    {
        int count = _images.Length;
        int index = 0;

        while (true)
        {
            for (int i = 0; i < count; i++)
            {
                float alpha = 0.3f;

                if (i == index)
                {
                    alpha = 1f;
                }
                else if (i == (index - 1 + count) % count)
                {
                    alpha = 0.85f;
                }
                else if (i == (index - 2 + count) % count)
                {
                    alpha = 0.7f;
                }

                _images[i].canvasRenderer.SetAlpha(alpha);
            }

            index = (index + 1) % count;
            yield return new WaitForSeconds(speed);
        }
    }
}