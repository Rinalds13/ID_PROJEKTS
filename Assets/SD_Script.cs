using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SD_Script : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Sprite SG1;
    public Sprite SG_S;

    private Image image;

    void Start()
    {
        image = GetComponent<Image>();
        image.sprite = SG1;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        image.sprite = SG_S;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        image.sprite = SG1;
    }
}