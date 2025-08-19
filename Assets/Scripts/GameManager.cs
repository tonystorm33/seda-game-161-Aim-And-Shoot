using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public enum GamePhase
{
    Prepare, Start, Play, GameOver, DoNothing
}

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public SettingsUI settingsUI;
    public PlayUI playUI;
    public ResultUI resultUI;

    [SerializeField]
    GameObject flyCoinPrefab;

    [HideInInspector]
    public GamePhase gp;
    

    UserInput userInput;
    LevelData curLevelData;
    public int curLevel;


    [Header("Game Settings")]
    public int bulletCount = 5;

    [Header("UI")]
    public Text bulletText;
    public GameObject winPanel;
    public GameObject losePanel;

    private int targetCount;
    public Player player;
    public bool isOnDrag = false;
    public float rotateSpeed = 0.2f;   // 控制灵敏度
    private float lastMouseX;
    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    // Start is called before the first frame update
    void Start()
    {
        G.dc.Load();
        InitGameData();
        playUI.UpdateUI(curLevel);
        userInput = new UserInput(ControlStart, ControlMove, ControlStationary, ControlEnd);
        gp = GamePhase.Prepare;

        // 新写法：用接口管理目标，不用弃用的 FindObjectsOfType
        Target[] targets = Object.FindObjectsByType<Target>(FindObjectsSortMode.None);
        targetCount = targets.Length;
        UpdateUI();
    }
    public void UseBullet()
    {
        bulletCount--;
        UpdateUI();

        if (bulletCount <= 0 && targetCount > 0)
        {
            Lose();
        }
    }
    public void AddBullet(int amount)
    {
        bulletCount += amount;
        UpdateUI();
    }
    void UpdateUI()
    {
        if (bulletText != null)
            bulletText.text = "Bullets: " + bulletCount;
    }

    void Win() => playUI.ShowVictoryPanel();
    void Lose() => playUI.ShowFailPanel();
    public void TargetDestroyed()
    {
        targetCount--;
        if (targetCount <= 0)
        {
            Win();
        }
    }
    void InitGameData()
    {
        curLevel = PlayerPrefs.GetInt(G.LEVEL, 1);
        curLevelData = G.dc.gd.GetLevelData(curLevel);
    }

    public LevelData CurrentLevelData()
    {
        return curLevelData;
    }

    // Update is called once per frame
    void Update()
    {
        switch (gp)
        {
            case GamePhase.Start:
                break;
            case GamePhase.Play:
                userInput?.UserControl();
                break;
        }
    }
    public void GameStart()
    {
        gp = GamePhase.Play;
    }
    public void GameEnd()
    {
        gp = GamePhase.GameOver;
    }
    void ControlStart(Vector2 pos)
    {
        lastMouseX = Input.mousePosition.x;
    }

    void ControlMove(Vector2 pos)
    {
        isOnDrag = true;
        if (isOnDrag)
        {
            float deltaX = Input.mousePosition.x - lastMouseX;

            // 根据横向移动旋转枪口（绕Y轴转）
            player.shooter.transform.Rotate(Vector3.up, deltaX * rotateSpeed, Space.World);

            lastMouseX = Input.mousePosition.x;
        }
        // 取鼠标屏幕位置 → 转换到世界坐标
    }

    void ControlStationary(Vector2 pos)
    {
        //ControlMove(pos);
    }

    void ControlEnd(Vector2 pos)
    {
        if (!isOnDrag)
        {
            player.shooter.Shoot();
        }
        isOnDrag = false;
    }

    public void GameOver()
    {
        gp = GamePhase.GameOver;
    }

    public void AddMoney(int amount)
    {
        G.dc.AddMoney(amount);
        G.dc.Save();
        playUI.UpdateUI(curLevel);
    }

    void AddLevel()
    {
        PlayerPrefs.SetInt(G.LEVEL, curLevel + 1);
    }

    public void ReloadLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void NextLevel()
    {
        AudioManager.instance?.Tap();
        AddLevel();
        ReloadLevel();
    }

    public void ShowSettings()
    {
        AudioManager.instance?.Tap();
        settingsUI.Show();
    }

    public void GoToShopScene()
    {
        AudioManager.instance?.Tap();
        SceneManager.LoadScene(Scenes.SHOP_SCENE);
    }

    public void ShowResult()
    {
        AudioManager.instance?.Tap();
        resultUI.ShowResult();
    }

    public void FlyCoins(int amount, int count, Vector3 startPos)
    {
        //AudioManager.instance?.PlaySfx(AudioManager.instance.bonusCoins, 0, 0.5f);
        Haptics.Feedback();
        StartCoroutine(FLyCoins_(amount, count, startPos));
    }

    IEnumerator FLyCoins_(int amount, int count, Vector3 startPos)
    {
        float timer = 0, duration = G.FLY_COINS_DURATION;
        Vector3 targetPos = playUI.CollectMoneyPosition();
        List<FlyCoin> flyCoins = new List<FlyCoin>();
        var canvas = GameObject.Find("Canvas");
        for (var i = 0; i < count; i++)
        {
            var fd = Instantiate(flyCoinPrefab, canvas.transform).GetComponent<FlyCoin>();
            fd.startPos = startPos + new Vector3(Random.Range(-fd.range, fd.range), Random.Range(-fd.range, fd.range));
            flyCoins.Add(fd);
        }


        while (timer < duration)
        {
            timer += Time.deltaTime;
            yield return new WaitForEndOfFrame();
            foreach (var fd in flyCoins)
            {
                fd.transform.position = Vector3.Slerp(fd.startPos, targetPos, timer / duration);
            }

        }

        playUI.BlowCoinText();
        yield return new WaitForSeconds(0.1f);
        AddMoney(amount);

        foreach (var fd in flyCoins)
        {
            Haptics.Feedback();
            Destroy(fd.gameObject);
        }
    }
}
