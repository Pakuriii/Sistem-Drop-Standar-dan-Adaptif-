using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public GameObject lootPanel;
    public TextMeshProUGUI idText;
    public TextMeshProUGUI weaponTypeText;
    public TextMeshProUGUI statsText;
    public TextMeshProUGUI atkText;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI spdText;

    private Weapon currentWeapon;

    void Awake()
    {
        Instance = this;
        lootPanel.SetActive(false);
    }

    public void ShowLoot(Weapon weapon)
    {
        currentWeapon = weapon;

        idText.text = "Drop ID : " + weapon.dropID;
        weaponTypeText.text = "Weapon Type : " + weapon.weaponType;
        statsText.text = "Stats : ";
        atkText.text = "ATK : " + weapon.atk;
        hpText.text = "HP   : " + weapon.hp;
        spdText.text = "SPD : " + weapon.spd;

        lootPanel.SetActive(true);
    }

    public void TakeWeapon()
    {
        Debug.Log("Weapon diambil: " + currentWeapon.weaponType);
        lootPanel.SetActive(false);
    }
}
