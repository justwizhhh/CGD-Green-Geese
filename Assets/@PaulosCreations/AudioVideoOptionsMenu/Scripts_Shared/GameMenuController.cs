using UnityEngine;
using UnityEngine.UI;

namespace PaulosMenuController
{
    public class GameMenuController : BaseMenuUI
    {
        [Space(10)]
        public GameObject MainMenuUI;

        [Space(10)]
        public int ResolutionIndex;
        public Button[] ResolutionButtons;

        public int RenderScaleIndex;
        public Button[] RenderScaleButtons;
        public Slider RenderScaleSlider;

        public int AnisotropicLevelIndex;
        [HideInInspector] public bool is_anisotropic_level_hidden = true;

        public override void MenuNavigate(int user_id, Vector2 direction)
        {
            base.MenuNavigate(user_id, direction);
            if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
            {
                if (is_input_allowed)
                {
                    if (direction.x != 0)
                    {
                        if (current_selection == ResolutionIndex)
                        {
                            ResolutionButtons[(int)((direction.x + 1) / 2)].onClick.Invoke();
                            StartCoroutine(InputDelayTimer());
                        }
                        else if (current_selection == RenderScaleIndex)
                        {
                            RenderScaleButtons[(int)((direction.x + 1) / 2)].onClick.Invoke();
                            StartCoroutine(InputDelayTimer());
                        }
                    }
                    else
                    {
                        current_selection = Mathf.Clamp(
                        current_selection + (int)Mathf.Sign(direction.y * -1),
                        0, MenuButtons.Count - 1);

                        if (is_anisotropic_level_hidden && current_selection == AnisotropicLevelIndex)
                            current_selection++;

                        MenuButtons[current_selection].Select();
                    }
                }
            }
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
                    PlayFadeAnim(LoadMenuScreen);
                }
            }
        }

        public void UpdateSlider(float change)
        {
            RenderScaleSlider.value += change;
        }

        public void LoadMenuScreen()
        {
            PlayFadeAnim(LoadMenuScreenAnim);
        }

        private void LoadMenuScreenAnim()
        {
            gameObject.SetActive(false);
            MainMenuUI.SetActive(true);
        }
    }
}
