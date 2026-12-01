
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonAnimation : MonoBehaviour, IButtonAnimation
{
    [SerializeField] private Image targetImage;
    [SerializeField] private TMP_Text targetText;

    [SerializeField] private Color selectedColor = new Color(1f, 0.4f, 0.65f);
    [SerializeField] private Color selectedTextColor = Color.white;

    [SerializeField] private float selectedScale = 1.15f;
    [SerializeField] private float duration = 0.15f;

    private Color defaultColor;
    private Color defaultTextColor;
    private Vector3 defaultScale;

    private void Awake()
    {
        if (targetImage == null)
            targetImage = GetComponent<Image>();

        if (targetImage != null)
            defaultColor = targetImage.color;

        if (targetText != null)
            defaultTextColor = targetText.color;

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
            targetImage.DOColor(selectedColor, duration);
        }

        if (targetText != null)
        {
            targetText.DOKill();
            targetText.DOColor(selectedTextColor, duration);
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
            targetImage.DOColor(defaultColor, duration);
        }

        if (targetText != null)
        {
            targetText.DOKill();
            targetText.DOColor(defaultTextColor, duration);
        }
    }

    private void OnDestroy()
    {
        transform.DOKill();

        if (targetImage != null)
            targetImage.DOKill();

        if (targetText != null)
            targetText.DOKill();
    }
}
