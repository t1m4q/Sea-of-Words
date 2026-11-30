using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ButtonAnimation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image targetImage;

    [Header("Selection Animation")]
    [SerializeField] private Color selectedColor = Color.gray;
    [SerializeField] private float selectedScale = 1.15f;
    [SerializeField] private float duration = 0.15f;

    private Color defaultColor;
    private Vector3 defaultScale;

    private void Awake()
    {
        if (targetImage == null)
            targetImage = GetComponent<Image>();

        if (targetImage != null)
            defaultColor = targetImage.color;

        defaultScale = transform.localScale;
    }

    public void PlaySelect()
    {
        transform.DOKill();

        transform.DOScale(
            defaultScale * selectedScale,
            duration
        ).SetEase(Ease.OutBack);

        if (targetImage != null)
        {
            targetImage.DOKill();

            targetImage.DOColor(
                selectedColor,
                duration
            );
        }
    }

    public void PlayDeselect()
    {
        transform.DOKill();

        transform.DOScale(
            defaultScale,
            duration
        ).SetEase(Ease.OutQuad);

        if (targetImage != null)
        {
            targetImage.DOKill();

            targetImage.DOColor(
                defaultColor,
                duration
            );
        }
    }

    private void OnDestroy()
    {
        transform.DOKill();

        if (targetImage != null)
            targetImage.DOKill();
    }
}