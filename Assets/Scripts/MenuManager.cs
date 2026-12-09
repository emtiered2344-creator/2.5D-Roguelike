using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] GameObject selectionMenu;
    [SerializeField] GameObject mainMenu;
    [SerializeField] string gameScene = "RoomMap";

    public void OpenSelection()
    {
        if (!selectionMenu.activeInHierarchy)
        {
            selectionMenu.SetActive(true);
            mainMenu.SetActive(false);
        }
        else
        {
            selectionMenu.SetActive(false);
            mainMenu.SetActive(true);
        }
    }

    public void SelectSword()
    {
        StartGame(Character.WeaponUse.Sword);
    }

    public void SelectBow()
    {
        StartGame(Character.WeaponUse.Bow);
    }

    public void SelectStaff()
    {
        StartGame(Character.WeaponUse.Staff);
    }

    public void SelectKatana()
    {
        StartGame(Character.WeaponUse.Katana);
    }

    public void SelectPistol()
    {
        StartGame(Character.WeaponUse.Pistol);
    }

    void StartGame(Character.WeaponUse weapon)
    {
        Character.SelectedWeapon = weapon;
        SceneManager.LoadScene(gameScene);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
