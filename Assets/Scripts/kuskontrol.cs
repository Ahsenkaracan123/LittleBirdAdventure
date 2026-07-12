using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class kuskontrol : MonoBehaviour
{
    public float yukselikhizi = 5f;
    private Rigidbody2D rb;

    [Header("UI Elemanları")]
    public TextMeshProUGUI skoryazisi;
    public TextMeshProUGUI perfectYazisi;
    public TextMeshProUGUI geriSayimMetni;
    public GameObject startButonNesnesi;

    [Header("Game Over Ayarları")]
    public GameObject gameOverAnaPaneli; 
    public TextMeshProUGUI GameOverYazisi;
    public GameObject skorTablosuKutusu;
    public TextMeshProUGUI panelIciNormalSkorYazisi;
    public TextMeshProUGUI panelIciEnYuksekSkorYazisi;

    [Header("Ses Ayarları (Audio)")]
    public AudioSource sesKaynagi;
    public AudioClip kanatSesi;
    public AudioClip puanSesi;
    public AudioClip sayimSesi;
    public AudioClip yanmaSesi;
    public AudioClip perfectSesi;

    private int skor = 0;
    private bool oyunBittimi = false;
    private bool oyunBasladiMi = false;
    private Coroutine bolumGecisCoroutini;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (sesKaynagi == null) sesKaynagi = GetComponent<AudioSource>();
        if (sesKaynagi == null) sesKaynagi = gameObject.AddComponent<AudioSource>();

        sesKaynagi.ignoreListenerPause = true;

        // Oyun başında panelleri jilet gibi gizle
        if (geriSayimMetni != null) geriSayimMetni.gameObject.SetActive(false);
        if (gameOverAnaPaneli != null) gameOverAnaPaneli.SetActive(false);
        if (perfectYazisi != null) perfectYazisi.gameObject.SetActive(false);

        string suAnkiSahne = SceneManager.GetActiveScene().name;

        
        if (suAnkiSahne == "SampleScene")
        {
            skor = 0;
            PlayerPrefs.SetInt("MevcutSkor", 0);
            if (startButonNesnesi != null) startButonNesnesi.SetActive(true);

            Time.timeScale = 0f;
            oyunBasladiMi = false;
        }
        else if (suAnkiSahne == "Bolum2")
        {
            if (startButonNesnesi != null) startButonNesnesi.SetActive(false);
            skor = PlayerPrefs.GetInt("MevcutSkor", 20);
            StartCoroutine(GeriSayimRoutine(2));
        }
        else if (suAnkiSahne == "bolum3_temiz")
        {
            if (startButonNesnesi != null) startButonNesnesi.SetActive(false);
            skor = PlayerPrefs.GetInt("MevcutSkor", 40);
            StartCoroutine(GeriSayimRoutine(3));
        }

        if (skoryazisi != null) skoryazisi.text = skor.ToString();
    }

    void Update()
    {
        if (Time.timeScale == 0f && !oyunBasladiMi) return;
        if (oyunBittimi) return;

        if (Input.GetKeyDown(KeyCode.Space) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
        {
            if (rb != null)
            {
                rb.velocity = Vector2.up * yukselikhizi;
                SesiOynat(kanatSesi);
            }
        }
    }

    public void OyunuBaslatButonu()
    {
        if (startButonNesnesi != null) startButonNesnesi.SetActive(false);
        StartCoroutine(GeriSayimRoutine(1));
    }

    IEnumerator GeriSayimRoutine(int bolumNo)
    {
        oyunBasladiMi = false;
        Time.timeScale = 0f;

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.gravityScale = 0;
        }

        if (geriSayimMetni != null)
        {
            geriSayimMetni.gameObject.SetActive(true);

            geriSayimMetni.text = "STAGE " + bolumNo;
            yield return new WaitForSecondsRealtime(1.2f);

            geriSayimMetni.text = "3";
            
            yield return new WaitForSecondsRealtime(1f);

            geriSayimMetni.text = "2"; 
            
            yield return new WaitForSecondsRealtime(1f);

            geriSayimMetni.text = "1";
            
            yield return new WaitForSecondsRealtime(1f);

            geriSayimMetni.text = "FLY!";
            
            yield return new WaitForSecondsRealtime(1f);

            geriSayimMetni.gameObject.SetActive(false);
        }

        Time.timeScale = 1f;
        if (rb != null) rb.gravityScale = 1.2f;
        oyunBasladiMi = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (oyunBittimi) return;
        if (!oyunBasladiMi) return;

        if (collision.gameObject.CompareTag("Skor"))
        {
           
            skor++;
            if (skoryazisi != null) skoryazisi.text = skor.ToString();
            SesiOynat(puanSesi);

            PlayerPrefs.SetInt("MevcutSkor", skor);
            PlayerPrefs.Save();

            string suAnkiSahne = SceneManager.GetActiveScene().name;

            if (suAnkiSahne == "SampleScene" && skor >= 20)
            {
                if (bolumGecisCoroutini != null) StopCoroutine(bolumGecisCoroutini);
                bolumGecisCoroutini = StartCoroutine(BölümGecisRoutine("Bolum2"));
            }
            else if (suAnkiSahne == "Bolum2" && skor >= 40)
            {
                if (bolumGecisCoroutini != null) StopCoroutine(bolumGecisCoroutini);
                bolumGecisCoroutini = StartCoroutine(BölümGecisRoutine("bolum3_temiz"));
            }
        }
    }

    IEnumerator BölümGecisRoutine(string sonrakiSahne)
    {
        if (perfectYazisi != null) perfectYazisi.gameObject.SetActive(true);
        SesiOynat(perfectSesi);
        yield return new WaitForSeconds(0.8f);
        if (perfectYazisi != null) perfectYazisi.gameObject.SetActive(false);

        SceneManager.LoadScene(sonrakiSahne);
    }

    private void OnCollisionEnter2D(Collision2D collision) // Engele çarptığında oyun biter.
    {
        if (collision.gameObject.CompareTag("Engel") && !oyunBittimi)
        {
            if (bolumGecisCoroutini != null) StopCoroutine(bolumGecisCoroutini);
            SesiOynat(yanmaSesi);
            OyunBitti();
        }
    }

    void SesiOynat(AudioClip klip)
    {
        if (klip != null && sesKaynagi != null)
        {
            sesKaynagi.PlayOneShot(klip);
        }
    }

    void OyunBitti()
    {
        oyunBittimi = true;
        Time.timeScale = 0f;

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.gravityScale = 0;
        }
        // Yeni skor bir önceki skordan yüksek olursa en yüksek skor oluyor.
        int enYuksekSkor = PlayerPrefs.GetInt("EnYuksekSkor", 0);
        if (skor > enYuksekSkor)
        {
            enYuksekSkor = skor;
            PlayerPrefs.SetInt("EnYuksekSkor", enYuksekSkor);
            PlayerPrefs.Save();
        }

        if (panelIciNormalSkorYazisi != null) panelIciNormalSkorYazisi.text = "Score: " + skor;
        if (panelIciEnYuksekSkorYazisi != null) panelIciEnYuksekSkorYazisi.text = "Best Score: " + enYuksekSkor;

        
        if (gameOverAnaPaneli != null)
        {
            gameOverAnaPaneli.SetActive(true);
        }
    }

    public void YenidenBaslat()
    {
        PlayerPrefs.SetInt("MevcutSkor", 0);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }
}