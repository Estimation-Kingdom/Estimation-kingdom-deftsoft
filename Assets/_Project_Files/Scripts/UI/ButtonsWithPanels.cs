using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonsWithPanels : MonoBehaviour
{
    [Header("The Buttons and their respective panels must be in same order")]
    [SerializeField] Button[] buttons;
    [SerializeField] GameObject[] panels;
    [SerializeField] Sprite selectedSprite;
    [SerializeField] Sprite unselectedSprite;

    public Button addFriendButton; // Reference to your Button component
    public Button myFriendButton; // Reference to your Button component
    public Button friendRequestButton; // Reference to your Button component
    public Button invitefriendButton; // Reference to your Button component
    public Button english_AudioLeftToggle_Button; // Reference to your Button component
    public Button arabic_AudioRightToggle_Button; // Reference to your Button component
    public Sprite customSelectedSprite; // Reference to the sprite you want to use for the selected state
    public Sprite customUnSelectedSprite; // Reference to the sprite you want to use for the selected state

    Button currentButton;
    GameObject currentPanel;

    public static ButtonsWithPanels instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    private void OnEnable()
    {
        if (buttons[0] != null) buttons[0].GetComponent<Image>().sprite = selectedSprite;
        if (panels[0] != null) panels[0].SetActive(true);

        for (int i = 0; i < buttons.Length; ++i)
        {
            var panel = panels[i];
            buttons[i].onClick.AddListener(() =>
            {
                foreach (GameObject go in panels) { go.SetActive(false); }
                panel.SetActive(true);
                currentPanel = panel;

                foreach (Button btn in buttons)
                {
                    btn.GetComponent<Image>().sprite = unselectedSprite;
                }

                currentButton = EventSystem.current.currentSelectedGameObject.GetComponent<Button>();
                EventSystem.current.currentSelectedGameObject.GetComponent<Image>().sprite = selectedSprite;
                //UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.SearchUsers_InputField_Path).onValueChanged.RemoveAllListeners();
            });
        }

        UI_Handler.SetUserContent();

	}

    private void OnDisable()
    {
        if(instance!=null)
        {
            foreach (GameObject go in panels)
            {
                go.SetActive(false);
            }

            foreach (Button btn in buttons)
            {
                btn.GetComponent<Image>().sprite = unselectedSprite;
            }
        }
        
        if(UIManager.Instance !=null)
        {
            UIManager.Instance.GetInputField(UI_Library.InputField, UI_Library.SearchUsers_InputField_Path)?.onValueChanged.RemoveAllListeners();
        }
        
    }
}
