using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Exit_script : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public Sprite Exit1;
    public Sprite Exit2;

    private Image image;

    void Start()
    {
        image = GetComponent<Image>();
        image.sprite = Exit1;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        image.sprite = Exit2;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        image.sprite = Exit1;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
