using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameCompleteManager : MonoBehaviour
{
    [SerializeField] private Button menuButton;
    void Start()
    {
        menuButton.onClick.AddListener(() =>
        {
            OptionsController.Instance.GetDesrtoy();
            SceneIndexManager.Instance.GetDestroy();
            GameInput.Instance.GetDesrtoy();
            Invoke("GotoStartMenu", 2f);
        });
    }

    private void GotoStartMenu()
    {
        SceneManager.LoadScene(1);
        SaveManager.instance.SetSavedLevelIndex(2);
    }
}
