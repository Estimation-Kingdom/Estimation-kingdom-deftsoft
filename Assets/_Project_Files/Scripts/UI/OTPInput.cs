using UnityEngine;
using UnityEngine.UI;

public class OTPInput : MonoBehaviour
{
    public InputField[] otpFields;

    private void Start()
    {
        for (int i = 0; i < otpFields.Length; i++)
        {
            int index = i;
            otpFields[i].onValueChanged.AddListener((value) => OnValueChanged(index, value));
        }
    }

    private void OnValueChanged(int index, string value)
    {
        if (value.Length > 0 && index < otpFields.Length - 1)
        {
            otpFields[index + 1].MoveTextEnd(false);
        }
        else if (value.Length == 0 && index > 0)
        {
            otpFields[index - 1].MoveTextEnd(false);
        }
    }
}
