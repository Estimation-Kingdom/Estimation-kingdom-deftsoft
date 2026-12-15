using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OTPUI : MonoBehaviour
{
    InputField[] otpIFs;

    private void Start()
    {
        otpIFs = GetComponentsInChildren<InputField>();
    }

    private void OnDisable()
    {
        foreach (InputField IF in otpIFs) IF.text = "";
    }
}
