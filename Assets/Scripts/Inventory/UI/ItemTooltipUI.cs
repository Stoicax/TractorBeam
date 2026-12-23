using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ItemTooltipUI : MonoBehaviour
{
    [SerializeField] private GameObject tooltipPanel;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private bool tooltipsEnabled = true;

    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform tooltipRect;
    [SerializeField] private Vector2 offset = new(15f, -15f);
    private void Awake()
    {
        Hide();
    }
    private void Update()
    {
        if (!tooltipsEnabled || !tooltipPanel.activeInHierarchy
        || Mouse.current == null)
            return;

        Vector2 mousePos = Mouse.current.position.ReadValue();

        Vector2 position = mousePos + offset;

        float width = tooltipRect.rect.width * canvas.scaleFactor;
        float height = tooltipRect.rect.height * canvas.scaleFactor;

        position.x = Mathf.Clamp(position.x,0, (Screen.width - width));
        position.y = Mathf.Clamp(position.y, 0, (Screen.height - height));

        tooltipRect.position = position;



    }
    public void Show(ItemData item)
    {
        if (!tooltipsEnabled || item == null)
        {
            Hide();
            return;
        }

        itemNameText.text = item.ItemName;
        descriptionText.text = item.ItemDescription;
        tooltipPanel.SetActive(true);

    }
    public void SetTooltipsEnabled(bool enabled)
    {
        tooltipsEnabled = enabled;

        if (enabled == false)
            Hide();
    }
    public void Hide()
    {
        tooltipPanel.SetActive(false);

    }
}
