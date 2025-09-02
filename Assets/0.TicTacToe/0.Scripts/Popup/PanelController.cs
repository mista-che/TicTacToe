using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]

public class PanelController : MonoBehaviour
{
    // rect transform of the popup window. != CanvasGroup, which is the whole screen
    [SerializeField] private RectTransform popup_window_transform;

    private CanvasGroup _background_canvas_group;

    private void Awake()
    {
        _background_canvas_group = GetComponent<CanvasGroup>();
    }

    public void Show()
    {
        // fully transparent and size 0 (initializes fields before animating)
        _background_canvas_group.alpha = 0;
        popup_window_transform.localScale = Vector3.zero;

        // animates transition using Tweening
        // Ease -> various interpolation curves
        _background_canvas_group.DOFade(1, 0.3f).SetEase(Ease.Linear);
        popup_window_transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
    }

    public void Hide()
    {
        // fully visible (initializes fields before animating)
        _background_canvas_group.alpha = 1;
        popup_window_transform.localScale = Vector3.one;

        _background_canvas_group.DOFade(0, 0.3f).SetEase(Ease.Linear);
        popup_window_transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBack);
    }
}
