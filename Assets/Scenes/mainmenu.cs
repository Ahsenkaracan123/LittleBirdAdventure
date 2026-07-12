using UnityEngine;
using UnityEngine.UI; // Butonu kodla bulabilmek için bu satýr þart kanka!

public class mainmenu : MonoBehaviour
{
    public GameObject girisEkrani; // Canvas veya panelin
    public GameObject startButonu; // Ekrandan gitmeyen o inatçý butonu buraya baðlayacaðýz

    void Start()
    {
        Time.timeScale = 0; // Oyun baþladýðýnda zamaný durdurur
    }

    public void OyunuBaslat()
    {
        girisEkrani.SetActive(false); // Giriþ ekranýný kapatýr

        if (startButonu != null)
        {
            startButonu.SetActive(false); // START butonunu da þak diye gizler!
        }

        Time.timeScale = 1; // Zamaný baþlatýr, oyun akar!
    }
}