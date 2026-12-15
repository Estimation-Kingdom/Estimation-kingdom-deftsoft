using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ForgotPassUI : MonoBehaviour
{
    InputField[] IFs;

    private void Start()
    {
        IFs = GetComponentsInChildren<InputField>();
    }

    private void OnDisable()
    {
        foreach (InputField IF in IFs) IF.text = "";
    }
}
