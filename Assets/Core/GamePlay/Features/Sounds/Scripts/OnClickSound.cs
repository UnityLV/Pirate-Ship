using UnityEngine.EventSystems;

public class OnClickSound : SoundBase ,IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Play();            
    }
}