using UnityEngine;


public class btn_script : MonoBehaviour
{
    public void TombolDitekan()
    {
        Debug.Log("Tombol telah berhasil ditekan!");
            

        Weapon generatedWeapon = LootManager.Instance.CreateAndStoreWeapon(); 
        UIManager.Instance.ShowLoot(generatedWeapon);
    }
}