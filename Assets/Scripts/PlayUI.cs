using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayUI : MonoBehaviour
{
    [SerializeField]
    Text tipText, coinText, levelText;
    [SerializeField]
    Image moneyIcon;
    [SerializeField]
    Button nextButton;
    [SerializeField]
    Animator coinTextAnim;

    public Button tapToPlayBtn;
    public Text moneyText;

    public GameObject victoryPanel, failPanel;
    [SerializeField] Text rewardText;

    private int artjnrtjnhaerhe = 0;

    private bool radhbaehnear;
    [SerializeField] GameObject panel, pointer, multipleButton, noTanksButton;
    public Text bubbleText, onlyMoneyText;

    private void Start()
    {
        tapToPlayBtn.onClick.AddListener(TapToPlay);
        multipleButton.GetComponent<Button>().onClick.AddListener(MultipleButtonClick);
        noTanksButton.GetComponent<Button>().onClick.AddListener(NextBtnOnClick);
        //SDKManager.Instance.canShowShowInterstitialAd = true;
    }
    private void Update()
    {
        if (panel.activeSelf == true)
        {
            multipleButton.GetComponentInChildren<Text>().text = (artjnrtjnhaerhe * GetMultipleInfo()).ToString();
        }
    }

    public void ShowVictoryPanel()
    {
        gameObject.SetActive(true);
        victoryPanel.SetActive(true);
        artjnrtjnhaerhe = Random.Range(100, 200);
        PointMoveToTargetPoint(new Vector3(0, 0, 53), new Vector3(0, 0, -53));
        SettlementMoney();
        //CreateMoneyImage(10);
        //GameManager.Instance.FlyCoins(money, 5, transform.position);
    }

    public void ShowFailPanel()
    {
        gameObject.SetActive(true);
        failPanel.SetActive(true);
    }
    public void SetSettlementMoney(int money)
    {
        GameManager.instance.AddMoney(money);
    }
    public void TapToPlay()
    {
        GameManager.instance.GameStart();
        tapToPlayBtn.gameObject.SetActive(false);
    }
    public void UpdateUI(int curLevel = 1)
    {
        coinText.text = G.FormatNum(G.dc.GetMoney());
        levelText.text = "Level " + curLevel;
    }

    public IEnumerator MoneyFly(Transform moneyImage)
    {
        yield return new WaitForSeconds(Random.Range(0.0f, 0.1f));
        float time = Random.Range(0.1f, 0.3f);
        float timeRation = 1 / time;
        Vector3 original = moneyImage.transform.position;
        Vector3 nextStation = moneyImage.transform.position + (moneyImage.transform.position - moneyText.transform.position);
        while (time > 0)
        {
            time -= Time.deltaTime;
            moneyImage.transform.position = Vector3.Lerp(original, nextStation, 1 - time * timeRation);
            yield return null;
        }
        yield return new WaitForSeconds(Random.Range(0.0f, 0.1f));
        time = Random.Range(1.1f, 1.3f); ;
        timeRation = 1 / time;
        while (time > 0)
        {
            time -= Time.deltaTime;
            moneyImage.transform.position = Vector3.Lerp(nextStation, GameManager.instance.playUI.moneyIcon.transform.position, 1 - time * timeRation);
            yield return null;
        }
        Destroy(moneyImage.gameObject);
    }

    int GetMultipleInfo()
    {
        int multiple = 1;
        float angle = Mathf.Abs(pointer.transform.eulerAngles.z - 180 > 0 ? pointer.transform.eulerAngles.z - 360 : pointer.transform.eulerAngles.z);

        if (angle < 10)
        {
            multiple = 5;
        }
        else if (angle < 25)
        {
            multiple = 4;
        }
        else if (angle < 40)
        {
            multiple = 3;

        }
        else if (angle < 55)
        {
            multiple = 2;
        }
        return multiple;
    }
    //结算钱
    public void SettlementMoney()
    {
        bubbleText.text = "+" + artjnrtjnhaerhe.ToString();
        onlyMoneyText.text = "$" + artjnrtjnhaerhe.ToString();
    }
    void PointMoveToTargetPoint(Vector3 initialV3, Vector3 taget)
    {
        pointer.transform.DORotate(taget, 1).OnComplete(() => {
            PointMoveToTargetPoint(taget, initialV3);
        });
    }

    public void MultipleButtonClick()
    {
        SDKManager.GALogRewardAdOnClick("GALogRewardAdOnClick");
        SDKManager.Instance.ShowRewardAd(() =>
        {
            multipleButton.GetComponent<Button>().enabled = false;
            StartCoroutine(MultipleButtonClickAnimation_awofaiwfhawfawfaw());
            SDKManager.GALogRewardAdRewardReceived("GALogRewardAdRewardReceived");
            SDKManager.GALogComplete(GameManager.instance.curLevel.ToString());
        });
        pointer.transform.DOKill();
    }
    IEnumerator MultipleButtonClickAnimation_awofaiwfhawfawfaw()
    {
        int multiple = GetMultipleInfo();
        int money = artjnrtjnhaerhe;
        yield return new WaitForSeconds(0.5f);

        GameManager.instance.FlyCoins(money * multiple, money * multiple / 10, multipleButton.transform.position);

        yield return new WaitForSeconds(1f);

        NextLevel();
    }
    public void NextBtnOnClick()
    {
        if (radhbaehnear) return;
        radhbaehnear = true;

        GameManager.instance.FlyCoins(artjnrtjnhaerhe, Mathf.Min(artjnrtjnhaerhe / 10, 10), rewardText.transform.position);

        Invoke("NextLevel_", 1f);
    }
    private void NextLevel_()
    {
        NextLevel();
    }

    public void Retry()
    {
        SDKManager.Instance.ShowInterstitialVideo(() => {
            AudioManager.instance?.Tap();
            GameManager.instance.ReloadLevel();
        });
    }
    public void NextLevel()///下一关
    {
        GameManager.instance.NextLevel();
    }


























    public Vector3 CollectMoneyPosition()
    {
        return moneyIcon.transform.position;
    }

    public void ShowTip(string v = null)
    {
        if (v != null)
            tipText.text = v;
        tipText.gameObject.SetActive(true);
    }

    public void HideTip()
    {
        tipText.gameObject.SetActive(false);
    }

    public void ShowNextButton()
    {
        nextButton.gameObject.SetActive(true);
    }

    public void HideNextButton()
    {
        nextButton.gameObject.SetActive(false);
    }

    public void BlowCoinText()
    {
        if (!coinTextAnim.enabled)
            coinTextAnim.enabled = true;
        else
            coinTextAnim.SetTrigger("Blow");
    }

    public  void TestFlyMoney()
    {
        AudioManager.instance?.Tap();
        int amount = Random.Range(50, 200);
        GameManager.instance.FlyCoins(amount, amount / 10, transform.position);
    }

    public void TestToast()
    {
        AudioManager.instance?.Tap();
        ToastManager.Show("This is a test toast!");
    }

    public void TestHapticsFeedback(float intensity)
    {
        Haptics.Feedback(intensity);
    }
}
