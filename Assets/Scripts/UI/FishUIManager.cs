using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FishUIManager : MonoBehaviour
{
    public TextMeshProUGUI fishNameText;
    public Image fishImage;
    public FishStand currentStand;

    public void ShowFish(string fishName, Sprite fishSprite)
    {
        fishNameText.text = fishName;
        fishImage.sprite = fishSprite;
    }



    public void CatchFish()
    {
        currentStand.CheckFish();

        currentStand.CloseUI();
    }





}
