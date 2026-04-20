using UnityEngine;
using UnityEngine.UI;

public class CharacterImageSelector : MonoBehaviour
{
    public Sprite boySprite;
    public Sprite girlSprite;

    void Start()
    {
        string selectedCharacter = PlayerPrefs.GetString("SelectedCharacter", "Boy");

        Image image = GetComponent<Image>();
        if (selectedCharacter == "Boy")
        {
            image.sprite = boySprite;
        }
        else
        {
            image.sprite = girlSprite;
        }
    }
}
