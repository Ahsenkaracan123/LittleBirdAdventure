using UnityEngine;
using UnityEngine.SceneManagement;

public class odunhareket : MonoBehaviour
{
    public float hiz = 3f;

    void Start()
    {
        string suAnkiSahne = SceneManager.GetActiveScene().name;

        if (suAnkiSahne == "SampleScene")
        {
            hiz = 3.5f; // 1. Bölüm: Borular normal hızda geliyor.
        }
        else if (suAnkiSahne == "Bolum2")
        {
            //  2. BÖLÜM (BULUTLAR): Hızı belirgin şekilde artırdım.
            // artık bulutlar 1. bölüme göre çok daha seri akacak!
            hiz = 4.5f;
        }
        else if (suAnkiSahne == "Bolum3")
        {
            // 3. BÖLÜM (UZAY): UFO'lar daha sık gelmeye başlayacak.
            hiz = 8.0f;
        }
    }

    void Update()
    {
        // Nesneleri sola doğru yürütür
        transform.Translate(Vector3.left * hiz * Time.deltaTime);

        if (transform.position.x < -10f)
        {
            Destroy(gameObject);
        }
    }
}