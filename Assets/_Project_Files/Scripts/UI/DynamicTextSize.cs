using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class DynamicTextSize : MonoBehaviour
{
    public int maxCharacterCount = 20;
    public int thresholdCharacterCount = 14;
    private Text textComponent;
    private float originalFontSize;

    void Start()
    {
        textComponent = GetComponent<Text>();
        originalFontSize = textComponent.fontSize;
    }

    void Update()
    {
        if (textComponent.text.Length > thresholdCharacterCount)
        {
            float ratio = Mathf.Lerp(1, 0.76f, (float)(textComponent.text.Length - thresholdCharacterCount) / (maxCharacterCount - thresholdCharacterCount));
            textComponent.fontSize = Mathf.RoundToInt(originalFontSize * ratio);
        }
        else
        {
            textComponent.fontSize = Mathf.RoundToInt(originalFontSize);
        }
    }
}
