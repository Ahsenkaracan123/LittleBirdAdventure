using UnityEngine;

public class engeluretici : MonoBehaviour
{
    public GameObject engelPrefab; // Doðuracaðýmýz odun þablonu
    public float uretimSuresi = 2f; // Kaç saniyede bir yeni odun gelsin?
    private float zamanlayici = 0f;
    public float yukseklikAraligi = 2f; // Odunlarýn aþaðý-yukarý rastgele çýkmasý.

    void Update()
    {
        if (zamanlayici > uretimSuresi)
        {
            // Rastgele bir Y yüksekliði hesaplar.
            float rastgeleY = Random.Range(-yukseklikAraligi, yukseklikAraligi);

            // Odunlarý ekranýn sað tarafýnda rastgele yükseklikte üretir.
            Vector3 dogumPozisyonu = new Vector3(5f, rastgeleY, 0f);
            Instantiate(engelPrefab, dogumPozisyonu, Quaternion.identity);

            zamanlayici = 0f;
        }

        zamanlayici += Time.deltaTime;
    }
}