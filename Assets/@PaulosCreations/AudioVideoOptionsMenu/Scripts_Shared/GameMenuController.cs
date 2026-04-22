using UnityEngine;
using UnityEngine.UI;

namespace PaulosMenuController
{
    public class GameMenuController : BaseMenuUI
    {
        [Space(10)]
        public MainMenuUI MainMenuUIObj;
        public ScrollRect ScrollArea;
        public RectTransform ScrollButtonContainer;

        [Space(10)]
        public int ResolutionIndex;
        public Button[] ResolutionButtons;

        public int WindowModeIndex;
        public Button[] WindowModeButtons;

        [Space(10)]
        public int MusicVolumeIndex;
        public Button[] MusicVolumeButtons;
        public Slider MusicVolumeSlider;
        public int SoundVolumeIndex;
        public Button[] SoundVolumeButtons;
        public Slider SoundVolumeSlider;

        public int AnisotropicLevelIndex;
        [HideInInspector] public bool is_anisotropic_level_hidden = true;

        private void Start()
        {
            // Enable menu canvas but disable itself, just so default settings can be applied when the game boots
            // without automatically displaying the settings menu first
            transform.GetChild(0).gameObject.SetActive(true);
            gameObject.SetActive(false);
        }

        public override void OnEnable()
        {
            base.OnEnable();

            current_selection = 0;
            MenuButtons[current_selection].Select();
            GetButtonScrollRect();
        }

        public override void MenuNavigate(int user_id, Vector2 direction)
        {
            if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
            {
                if (is_input_allowed)
                {
                    if (direction.x != 0)
                    {
                        if (current_selection == ResolutionIndex)
                        {
                            FMODUnity.RuntimeManager.PlayOneShot(MenuMoveEvent);
                            ResolutionButtons[(int)((direction.x + 1) / 2)].onClick.Invoke();
                            StartCoroutine(InputDelayTimer());
                        }
                        else if (current_selection == WindowModeIndex)
                        {
                            FMODUnity.RuntimeManager.PlayOneShot(MenuMoveEvent);
                            WindowModeButtons[(int)((direction.x + 1) / 2)].onClick.Invoke();
                            StartCoroutine(InputDelayTimer());
                        }
                        else if (current_selection == MusicVolumeIndex)
                        {
                            FMODUnity.RuntimeManager.PlayOneShot(MenuMoveEvent);
                            MusicVolumeButtons[(int)((direction.x + 1) / 2)].onClick.Invoke();
                            StartCoroutine(InputDelayTimer());
                        }
                        else if (current_selection == SoundVolumeIndex)
                        {
                            FMODUnity.RuntimeManager.PlayOneShot(MenuMoveEvent);
                            SoundVolumeButtons[(int)((direction.x + 1) / 2)].onClick.Invoke();
                            StartCoroutine(InputDelayTimer());
                        }
                    }
                    else
                    {
                        current_selection = Mathf.Clamp(
                        current_selection + (int)Mathf.Sign(direction.y * -1),
                        0, MenuButtons.Count - 1);

                        // Skip 'Anisotropic Level' button if it has been hidden on the menu
                        if (is_anisotropic_level_hidden)
                        {
                            if (current_selection == AnisotropicLevelIndex)
                            {
                                if (direction.y < 0)
                                    current_selection++;
                                else
                                    current_selection--;
                            }
                        }

                        FMODUnity.RuntimeManager.PlayOneShot(MenuMoveEvent);
                        MenuButtons[current_selection].Select();
                        GetButtonScrollRect();
                    }
                }
            }
        }

        private void GetButtonScrollRect()
        {
            // Find the correct rect-transform to get the button's actual y position in the list
            // and to properly center the player's selection
            RectTransform rect;
            if (MenuButtons[current_selection].transform.parent.GetComponent<ContentSizeFitter>() != null)
            {
                rect = MenuButtons[current_selection].GetComponent<RectTransform>();
            }
            else
            {
                rect = MenuButtons[current_selection].transform.parent.GetComponent<RectTransform>();
            }
            UpdateScrollView(rect);
        }

        public void UpdateScrollView(RectTransform target)
        {
            // Move the scroll rect so that it contains and shows the currently-selected button
            Canvas.ForceUpdateCanvases();

            Vector2 new_pos =
                (Vector2)ScrollArea.transform.InverseTransformPoint(ScrollButtonContainer.position)
                - (Vector2)ScrollArea.transform.InverseTransformPoint(target.position);
            ScrollButtonContainer.anchoredPosition = new Vector2(
                ScrollButtonContainer.anchoredPosition.x, 
                new_pos.y - (ScrollArea.GetComponent<RectTransform>().sizeDelta.y / 2));
            /*
            ScrollButtonContainer.anchoredPosition = new Vector2(
                ScrollButtonContainer.anchoredPosition.x,
                Mathf.Abs(target.localPosition.y / 2) + (target.sizeDelta.y / 2));*/
        }


        public override void MenuConfirm(int user_id)
        {
            base.MenuConfirm(user_id);
            if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
            {
                if (is_input_allowed)
                {
                    MenuButtons[current_selection].onClick.Invoke();
                }
            }
        }

        public override void MenuCancel(int user_id)
        {
            base.MenuCancel(user_id);
            if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
            {
                if (is_input_allowed)
                {
                    LoadMenuScreen();
                }
            }
        }

        public void UpdateMusicVolumeSlider(float change)
        {
            MusicVolumeSlider.value += change;
        }

        public void UpdateSoundVolumeSlider(float change)
        {
            SoundVolumeSlider.value += change;
        }

        public void LoadMenuScreen()
        {
            PlayFadeAnim(LoadMenuScreenAnim);
        }

        private void LoadMenuScreenAnim()
        {
            gameObject.SetActive(false);
            MainMenuUIObj.current_selection = 2;
            MainMenuUIObj.gameObject.SetActive(true);
        }

        public void ForcePlayMoveSound()
        {
            FMODUnity.RuntimeManager.PlayOneShot(MenuMoveEvent);
        }
    }
}
