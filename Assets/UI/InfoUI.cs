using TMPro;
using UnityEngine;

public class InfoUI : MonoBehaviour
{
    [SerializeField] CanvasGroup infoPanel;
    [SerializeField] TMP_Text infoText;

    private float fadeOutSpeed = 0.3f;
    private bool fadingOut = true;

    void Update()
    {
        if (fadingOut) {
            infoPanel.alpha -= fadeOutSpeed * Time.deltaTime;

            if (infoPanel.alpha <= 0f)
            {
                infoPanel.alpha = 0f;
                fadingOut = false;
            }
        }
    }

    public void ShowInfoMessage(string text)
    {
        infoText.SetText(text);
        fadingOut = true;
        infoPanel.alpha = 1f;
    }
}
