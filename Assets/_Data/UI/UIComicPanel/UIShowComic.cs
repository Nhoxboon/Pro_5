using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIShowComic : NhoxBehaviour, IPointerDownHandler
{
    [SerializeField] protected Image[] comicPanel;
    [SerializeField] protected int imageIndex;
    [SerializeField] protected Transform btnToEnable;

    protected Image myImage;
    [SerializeField] protected bool comicShowOver;

    private Coroutine imageFade;

    protected override void Start()
    {
        base.Start();
        myImage = GetComponent<Image>();
        ShowNextImage();
    }

    protected void ShowNextImage()
    {
        if (comicShowOver) return;

        if (!HasCurrentImage())
        {
            FinishComicShow();
            return;
        }

        imageFade = StartCoroutine(ChangeImageAlpha(comicPanel[imageIndex], 1, 1.5f));
    }

    private bool HasCurrentImage()
    {
        return comicPanel != null && imageIndex >= 0 && imageIndex < comicPanel.Length;
    }

    private IEnumerator ChangeImageAlpha(Image image, float targetAlpha, float duration)
    {
        float time = 0;
        Color currentColor = image.color;
        float startAlpha = currentColor.a;

        while (time < duration)
        {
            time += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            image.color = new Color(currentColor.r, currentColor.g, currentColor.b, alpha);
            yield return null;
        }

        image.color = new Color(currentColor.r, currentColor.g, currentColor.b, targetAlpha);
        imageFade = null;
        imageIndex++;
        ShowNextImage();
    }

    protected void FinishComicShow()
    {
        comicShowOver = true;
        btnToEnable.gameObject.SetActive(true);
        myImage.raycastTarget = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        ShowNextImageOnClick();
    }

    protected void ShowNextImageOnClick()
    {
        if (comicShowOver || !HasCurrentImage()) return;

        if (imageFade != null)
        {
            StopCoroutine(imageFade);
            imageFade = null;
        }

        comicPanel[imageIndex].color = Color.white;
        imageIndex++;

        ShowNextImage();
    }
}
