using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Play_Script : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Sprite Play1;
    public Sprite Play2;

    private Image image;

    void Start()
    {
        image = GetComponent<Image>();
        image.sprite = Play1;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        image.sprite = Play2;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        image.sprite = Play1;
    }
}
