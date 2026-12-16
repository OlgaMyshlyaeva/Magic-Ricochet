using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Управляет отображением результатов на финальном экране.
/// Обрабатывает логику вывода рекордов и навигацию по сценам.
/// </summary>
public class EndGameUI : MonoBehaviour
{
    [Header("UI Elements")]
    //public TextMeshProUGUI statusText;    // Текст "VICTORY" или "GAME OVER"
    public GameObject PanelDefeat;
    public GameObject PanelWin;
    public GameObject PanelNewRecord;
    public TextMeshProUGUI finalTimeText;
    public TextMeshProUGUI recordTimeText;
    public TextMeshProUGUI DeltaRecordTimeText;
    public GameObject DeltaObject;
    public Sprite DeltaGreen;
    public Sprite DeltaPurple;
    //public TextMeshProUGUI bestTimeText;
    private SoundsMaster soundsMasterScript;

    [Header("Scene Names")]
    [SerializeField] private string gameSceneName = "_Scene_0";
    [SerializeField] private string menuSceneName = "StartScene";

    void Start()
    {
        
        GameObject soundsMaster = GameObject.Find("SoundMaster");
        soundsMasterScript = soundsMaster.GetComponent<SoundsMaster>();
        DisplayResults();
    }

    /// <summary>
    /// Загружает данные из PlayerPrefs и обновляет интерфейс.
    /// </summary>
    private void DisplayResults()
    {
        // Читаем время последней игры и рекорд
        float lastTime = PlayerPrefs.GetFloat("FinalTime", 0f);
        float bestTime = PlayerPrefs.GetFloat("BestTime", 0f);
        float lastBestTime = PlayerPrefs.GetFloat("LastBestTime", 0f);
        float DeltaBestAbdLastBest = Mathf.Abs(bestTime - lastBestTime);
        float DeltaLastAbdBestTime = Mathf.Abs(lastTime - bestTime);
        Image DeltaObjectImage = DeltaObject.GetComponent<Image>();

        //Debug.Log((decimal)DeltaLastAbdBestTime);
        //Debug.Log((DeltaLastAbdBestTime % 1F * 100));


        // Проверяем, был ли это выигрыш (логика из GameManager)
        // Для этого в GameManager.GameOver добавьте: PlayerPrefs.SetInt("IsWin", isWin ? 1 : 0);
        bool isWin = PlayerPrefs.GetInt("IsWin", 0) == 1;

        //Проигрывание звука
        if (isWin==false)
        {
            int randomNumber = Random.Range(1, 6);
            switch (randomNumber)
            {
                //Звук поражения 1
                case 1: soundsMasterScript.PlaySoundSadtromboneacappella(); break;

                //Звук поражения 2
                case 2: soundsMasterScript.PlaySoundSadtrombone1(); break;

                //Звук поражения  3
                case 3: soundsMasterScript.PlaySoundSadtromboneshort(); break;

                //Звук поражения  4
                case 4: soundsMasterScript.PlaySoundSadtromboneplayback(); break;

                //Звук поражения  5
                case 5: soundsMasterScript.PlaySoundSadtrombonecartoon(); break;
            }
        }
        else
        {
            soundsMasterScript.PlaySoundWin();
        }

        // 1. Устанавливаем заголовок
        if (isWin == false)
        {
            PanelDefeat.SetActive(true);
            PanelWin.SetActive(false);
        }
        else
        {
            PanelDefeat.SetActive(false);
            PanelWin.SetActive(true);
        }

            // 2. Выводим текущее время
            if (finalTimeText != null)
        {
            finalTimeText.text = string.Format("{0:00}:{1:00}.{2:00}s", Mathf.FloorToInt(lastTime / 60F), Mathf.FloorToInt(lastTime % 60F), Mathf.Min((int)(lastTime % 60F % 1F * 100), 99));
            if (recordTimeText != null) { recordTimeText.text = string.Format("{0:00}:{1:00}.{2:00}s", Mathf.FloorToInt(PlayerPrefs.GetFloat("BestTime") / 60F), Mathf.FloorToInt(PlayerPrefs.GetFloat("BestTime") % 60F), Mathf.Min((int)(PlayerPrefs.GetFloat("BestTime") % 60F % 1F * 100), 99)); }

        }

        // 3. Выводим лучший результат
        if (lastBestTime > bestTime || lastBestTime==0f)
        {
            PanelNewRecord.SetActive(true);

            //Вывод дельты (-)
            if (lastBestTime != 0f)
            {
                DeltaObjectImage.sprite = DeltaGreen;
                DeltaRecordTimeText.gameObject.SetActive(true);
                DeltaObject.SetActive(true);
                if ((Mathf.FloorToInt(DeltaBestAbdLastBest)) < 100)
                { DeltaRecordTimeText.text = string.Format("-{0:00}.{1:00}s", Mathf.FloorToInt(DeltaBestAbdLastBest) % 100F, Mathf.Min((int)(DeltaBestAbdLastBest % 60F % 1F * 100), 99)); }
                else
                { DeltaRecordTimeText.text = string.Format("-{0:00}s", Mathf.FloorToInt(DeltaBestAbdLastBest)); }
            }
            else
            {
                DeltaRecordTimeText.gameObject.SetActive(false);
                DeltaObject.SetActive(false);
            }

            lastBestTime = bestTime;
            PlayerPrefs.SetFloat("LastBestTime", lastBestTime);
        }
        else 
        { 
            PanelNewRecord.SetActive(false);

            //Вывод дельты (+)
            DeltaObjectImage.sprite = DeltaPurple;
            DeltaRecordTimeText.gameObject.SetActive(true);
            DeltaObject.SetActive(true);
            if ((Mathf.FloorToInt(DeltaLastAbdBestTime)) < 100)
            { DeltaRecordTimeText.text = string.Format("+{0:00}.{1:00}s", Mathf.FloorToInt(DeltaLastAbdBestTime) % 100F, Mathf.Min((int)(DeltaLastAbdBestTime % 60F % 1F * 100), 99)); }
            else
            { DeltaRecordTimeText.text = string.Format("+{0:00}s", Mathf.FloorToInt(DeltaLastAbdBestTime)); }
        }


    }

    // Методы для кнопок (удобно для настройки в инспекторе)
    public void RestartGame() 
    { 
        SceneManager.LoadScene(gameSceneName); 
    }

    public void ToMainMenu() 
    { 
        SceneManager.LoadScene(menuSceneName); 
    }

    public void Update()
    {
        /*
        if (Input.GetKeyDown(KeyCode.P))
        {
            PlayerPrefs.SetFloat("FinalTime", 35.730f);
            PlayerPrefs.SetFloat("BestTime", 22.660f);
            PlayerPrefs.SetFloat("LastBestTime", 22.660f);
            DisplayResults();
        }
        */
        
    }

}

