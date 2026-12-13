using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject mainMenuUI;
    [SerializeField] GameObject levelsUI;
    [SerializeField] TextMeshProUGUI levelName;
    [SerializeField] TextMeshProUGUI moneyText;
    [SerializeField] TextMeshProUGUI objectsText;
    [SerializeField] TextMeshProUGUI gradeText;
    [SerializeField] Button playButton;
    int levelType = 1;

    public void VisibleMenu()
    {
        levelsUI.SetActive(false);
        mainMenuUI.SetActive(true);
    }

    public void VisibleLevels()
    {
        levelsUI.SetActive(true);
        mainMenuUI.SetActive(false);
    }

    public void ChangeLevelInfo(Button button)
    {
        levelName.text = button.GetComponentInChildren<TextMeshProUGUI>().text;

        levelType = int.Parse(levelName.text.Split(" ")[1]);
    }

    public void StartLevel()
    {
        switch (levelType)
        {
            case 1: SceneManager.LoadScene("Level"); break;
            case 2: SceneManager.LoadScene("Level_02"); break;
            case 3: SceneManager.LoadScene("Level_03"); break;
            case 4: SceneManager.LoadScene("Level_04"); break;
            case 5: SceneManager.LoadScene("Level_05"); break;
            case 6: SceneManager.LoadScene("Level_06"); break;
            case 7: SceneManager.LoadScene("Level_07"); break;
            case 8: SceneManager.LoadScene("Level_08"); break;
            case 9: SceneManager.LoadScene("Level_09"); break;
            case 10: SceneManager.LoadScene("Level_10"); break;
            default: break;
        }
    }
}
