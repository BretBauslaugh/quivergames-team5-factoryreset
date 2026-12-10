using PrimeTween;
using System.Collections;
using FMOD.Studio;
using FMODUnity;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class QuotaManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private Resource _resource;
    [SerializeField] private ResourceType _canister;
    [SerializeField] private ResourceType _coin;
    [SerializeField] private BuildingGrid _buildingGrid;
    [Header("References")]
    [SerializeField] private Animator _scrappyAnimator;
    [SerializeField] private Shop _shop;
    [SerializeField] private GameObject _shopCanvas; //this will be hidden during the game over sequence
    [SerializeField] private GameObject _gameAudio; //we need to reference the gameobject thats playing Ambience and Music so we can turn it off when the game is over
    [SerializeField] private StudioEventEmitter _gameMusic; //music reference specifically needed to change the music parameters for the day and night cycles
    [SerializeField] private GameObject _pauseButton; //we need to reference the pause button gameobject because it needs to be disabled when its game over
    [SerializeField] private GameObject _quotaMetText; //gameobject is needed because of animation and SFX that would also need to be enabled. this is also the label that shows when quota is met before time ends
    [SerializeField] private UI.Tutorial tutorial;
    [SerializeField] private GameObject grandpaSpawner; //object with grandpaspawner
    [SerializeField] private GameObject _startDayButton; //start day button that should only appear in nighttime
    [SerializeField] private GameObject pauseButton; //disabling pause button just for victory panel

    
    //background images
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite dayBackground;
    [SerializeField] private Sprite nightBackground;
    
    
    [Header("Labels")]
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _timeWarningText;
    [SerializeField] private TMP_Text _canisterText;
    [SerializeField] private TMP_Text _nextRoundText;
    [SerializeField] private TMP_Text _postGameDetails; //for game over screen
    [Header("Label Animations")]
    [SerializeField] private ShakeSettings _timerAnimation;
    [SerializeField] private ShakeSettings _quotaAnimation;
    [Header("Panels")]
    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private GameObject _victoryPanel;
    [SerializeField] private GameObject _nextRoundPanel;
    [Header("Values")]
    [SerializeField] private float _roundTime = 120f;
    [SerializeField] private float _nightTime = 60f;
    [SerializeField] private int _startQuota = 1000;
    [SerializeField, Range(0f, 1f)] private float _baseGrowth = 0.10f;
    [SerializeField] private float _overshootWeight = 0.5f;
    [SerializeField] private float _maxGrowth = 1.0f;
    [SerializeField] private float _intermissionTime = 3f;
    [SerializeField] private int _coinBase = 10;
    [SerializeField] private int _coinPerRound = 5;
    [SerializeField] private float _coinOvershootWeight = 1f;
    [SerializeField] private float _maxCoinMultiplier = 3f;
    [SerializeField] private float _timePerRound = 15f;
    [SerializeField] private float _maxRoundTime = 300f;
    [SerializeField] private float firstWarning = 30f;
    [SerializeField] private float secondWarning = 10f;
    [SerializeField] private Vector3 _effectStart = new Vector3(0f,0f,0f);
    [SerializeField] private int victoryRound = 10; //meeting this day/round will make you win the game. 
    
    [Header("GAME OVER")]
    [SerializeField] private float _gameOverExplodeTime = 0.15f; //the time in between each module would explode when time reaches 0
    [SerializeField] private float _gameOverPanelTimeDelay = 1.5f; //the delay in when the game over pop up appears
    [SerializeField] private bool _gameOver; //game over panel will appear if this is true
    [Header("FMOD")]
    [SerializeField] private EventReference canisterCollectSfx;
    [SerializeField] private EventReference quotaMetSfx;
    [SerializeField] private EventReference timeTickingSfx;
    [SerializeField] private EventReference firstWarningSfx;
    [SerializeField] private EventReference secondWarningSfx; 
    [SerializeField] private EventReference dayTimeSfx;
    [Header("Event")]
    [SerializeField] private GameEvent _dayEvent;
    [SerializeField] private GameEvent _nightEvent;
    [Header("Debug")] [SerializeField] private bool autoWin;

    


    
    private EventInstance _timeTickingInstance; //declares instance for time ticking warning sfx so it would be played later in CheckTimeForWarnings()
    private float _timeLeft;
    private float _currentRoundTime;
    private float _timeChanged;
    private int _quota;
    private int _totalCanisters; //counting all canisters to show the total at the game over screen
    private int _round = 1;
    private bool _running;
    private bool _quotaMet;
    private bool _timeWarningPlaying; //prevents warning SFX from being spammed
    private string _previousCanister; //check to see when canister value is changed so the popup animation and SFX will play
    private string _extra;
    private int _explodedModules; //For the game over explosion section, we are counting how many modules have exploded and checking if it matches with the number of modules on the board so we can finish the sequence and display the game over panel. (check DestroyAll function)
    private float _addedTime;
    private int _victoryTotal; //carrying over total for victory panel, so value can be saved when player clicks on Continue Playing
    public bool _isNight { get; private set; } //public get so placeobject can read it 

    public static QuotaManager Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {  
        _timeTickingInstance = RuntimeManager.CreateInstance(timeTickingSfx);
        Time.timeScale = 1f;
        _quota = _startQuota;
        _running = true;
        _isNight = true;
        _nightEvent.Raise();
        _currentRoundTime = _roundTime;
        _timeLeft = _currentRoundTime;
        if (_gameOverPanel) _gameOverPanel.SetActive(false);
        if (_victoryPanel) _victoryPanel.SetActive(false);
        if (_nextRoundPanel) _nextRoundPanel.SetActive(false);
        if (_timeWarningText) _timeWarningText.text = ""; //makes sure warning dayNightText is blank at start
        if (_quotaMetText) _quotaMetText.SetActive(false);
        _previousCanister = $"{_resource.Get(_canister)}";
        RefreshUI();
        _scrappyAnimator.SetBool("Happy", false);
        if (backgroundImage) backgroundImage.sprite = nightBackground;
    }

    void Update()
    {
        // time
        if (!_running) return;
        _timeLeft -= Time.deltaTime;
        if (_timeLeft <= -1f) 
        {
            if (_isNight) //checks if its night after time ran out and changes to day instead of ending the quota
            {
                StartDay();
                return;
            } 
            Resolve(); 
            return;
        }
        //
        // canisters quota
        // 
        if (_resource.Get(_canister) >= _quota && _quotaMetText)
        {
            if (tutorial != null && tutorial.tutorialIndex == 2) tutorial.UpdateTutorial(3); //showing quota met for tutorial
            _quotaMetText.SetActive(true);
        }
        RefreshUI();
    }

        // WARNING TIMES AND TIME TICKING SFX
    void CheckTimeForWarnings() //checking _timeLeft if it passes the warning. this function will also play the time ticking sfx.
    {
        int time = (int)_timeLeft;
        if (time == firstWarning - 1)
        {
            if (!_timeWarningPlaying) Playsfx(firstWarningSfx);
            _timeWarningPlaying = true;
            _timeWarningText.text = $"{firstWarning} seconds left!";
            TimeTickingSFX(0);
            StartCoroutine(removeWarning(2));
        }

        if (time == secondWarning - 1)
        {
            if (!_timeWarningPlaying) Playsfx(secondWarningSfx);
            _timeWarningPlaying = true;
            _timeWarningText.text = $"{secondWarning} seconds left!";
            TimeTickingSFX(1);
            StartCoroutine(removeWarning(2));
        }

        if (time <= -1)
        {
            _timeWarningText.text = $"Quota Failed!";
        }
    }

    IEnumerator removeWarning(int time) //simple coroutine to disable warning label from above
    {
        yield return new WaitForSeconds(time);
        _timeWarningText.text = "";
        _timeWarningPlaying = false;
    }

    private void TimeTickingSFX(int value) //separate function because time ticking uses PARAMETERS. integer required to set value for parameter.
    {
        //if (instancePlaying(_timeTickingInstance)) _timeTickingInstance.stop(STOP_MODE.IMMEDIATE);
        _timeTickingInstance.setParameterByName("Urgent", value);
        if (!instancePlaying(_timeTickingInstance)) _timeTickingInstance.start();
    }

    public void PauseTimeTickingSFX(bool isPaused) //this public function exists so the pause screen can toggle the instance when someone pauses/unpauses the game. 
    {
        _timeTickingInstance.setPaused(isPaused);
    }

    bool instancePlaying(EventInstance instance)
    {
        PLAYBACK_STATE state;
        instance.getPlaybackState(out state);
        return state != PLAYBACK_STATE.STOPPED;
    }
    // 

    private void Resolve()
    {
        int total = _resource.Get(_canister);
        if (autoWin)
        {
            Debug.LogWarning("Reminder: Quota Met because Auto Win is on. Disable it in QuotaManager!");
            total = _quota + 1; //debug function
        }
        if(total >= _quota)
        {
            // QUOTA MET!
            if (_round == victoryRound) YouWin(total); //victory panel
            else QuotaMet(total);
        }
        else
        {
            // GAME OVER
            GameOver();
        }
    }

    private void YouWin(int total)
    {
        Time.timeScale = 0f;
        _victoryTotal = total;
        if (_gameAudio) _gameAudio.SetActive(false);
        if (pauseButton) pauseButton.SetActive(false);
        if (_victoryPanel) _victoryPanel.SetActive(true);
        _scrappyAnimator.SetBool("Happy", true);
    }

    public void ContinuePlaying()
    {
        Time.timeScale = 1f;
        if (_victoryPanel) _victoryPanel.SetActive(false);
        if (pauseButton) pauseButton.SetActive(true);
        QuotaMet(_victoryTotal);
    }

    private void GameOver()
    {
        if (tutorial) tutorial.ClearTutorial(); //wipe out any remaining tutorial popups
        _totalCanisters += _resource.Get(_canister);  //adding current quota to total (including any quota made during the current round) 
        _running = false;
        _timeLeft = 0f;
        _gameAudio.SetActive(false); //disables ambience and music gameobject, which would turn those sounds off.
        _pauseButton.SetActive(false); //disables pause button when game is over
        _shopCanvas.SetActive(false);
        StartCoroutine(DestroyAll(_gameOverExplodeTime)); //modules will start exploding
        StartCoroutine(ShowGameOverPanel(_gameOverPanelTimeDelay));
        _timeTickingInstance.stop(STOP_MODE.IMMEDIATE); //stops ticking sfx
        if (_postGameDetails) //updating game over panel
        {
            if (_totalCanisters == 0)
            {
                _postGameDetails.text = $"and you didn't even make any steam canisters!";
                return;
            }
            _postGameDetails.text = $"But hey, you got to Day {_round}\nand made {_totalCanisters} steam canisters!";
        }
    }

    private void QuotaMet(int total)
    {
        if (tutorial) tutorial.ClearTutorial(); //wipe out any remaining tutorial popups
        _totalCanisters += total; //adding current canisters to total for the game over screen
        _timeTickingInstance.stop(STOP_MODE.IMMEDIATE);
        float overshoot = (total - _quota) / (float)_quota;
        float growth = _baseGrowth;
        float coinMult = Mathf.Min(1f + overshoot * _coinOvershootWeight, _maxCoinMultiplier);
        int reward = Mathf.RoundToInt((_coinBase + _coinPerRound * (_round - 1)) * coinMult);
        _resource.Add(_coin, reward);
        _resource.Add(_canister, -total);
        _quota = (int)System.Math.Min(System.Math.Round(_quota * (1.0 + growth)), Resource.maxAmount);
        _round++;
        _quotaMet = false;
        CheckRoundPoolChanges();
        _currentRoundTime = Mathf.Min(_currentRoundTime + _timePerRound, _maxRoundTime);
        StartCoroutine(Intermission(reward));
    }

    public IEnumerator DestroyAll(float time)
    {
        foreach(var b in _buildingGrid.AllBuildings())
        {
            int buildingCount = _buildingGrid.AllBuildings().Count;
            b.TryDestroy(b.gameObject);
            _explodedModules++; //check _explodedModules integer for more information
            yield return new WaitForSeconds(time);
        }
    }

    public IEnumerator ShowGameOverPanel(float time)
    { 
        yield return new WaitForSeconds(time);
        if (_gameOverPanel)
        {
            _gameOverPanel.SetActive(true); //showing game over panel
            _timeWarningText.text = ""; //getting rid of quota failed dayNightText
            _timeWarningPlaying = false;
        } 
    }

    private void CheckRoundPoolChanges()
    {
        switch (_round)
        {
            case 3:
                _shop.currentPool = 2;
                _shop.UpdateShopPool();
                _extra = "\nMore items unlocked!";
                break;
            case 6:
                _shop.currentPool = 3;
                _shop.UpdateShopPool();
                _extra = "\nMore items unlocked!";
                break;
            default:
                _extra = "";
                break;
        }
            
        if (_round == 3) _shop.currentPool = 2;
        if (_round == 6) _shop.currentPool = 3;
        
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        _resource.ResetToStart();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void RefreshUI()
    {
        if(_timerText)
        {
            int t = Mathf.CeilToInt(Mathf.Max(_timeLeft, 0f));
            _timerText.text = $"<b>{t / 60}:{t % 60:00}</b>";
        }
        if (_canisterText)
        {
            string dayNightText = _isNight ? "Night" : "Day";
            int round = _isNight ? _round - 1 : _round;
            _canisterText.text = $"<b>{dayNightText} {round}</b>\nProduced: {_resource.Get(_canister)}\n Quota: {_quota}";
            if (_previousCanister != _canisterText.text) //checking if canister dayNightText actually changed
            {
                Tween.PunchScale(_canisterText.transform, _quotaAnimation);
                Playsfx(canisterCollectSfx);
            }
            _previousCanister = _canisterText.text;
        }
    }

    private IEnumerator Intermission(int reward)
    {
        _running = false;
        Time.timeScale = 0f;
        if (_pauseButton) _pauseButton.SetActive(false);
        if (_gameAudio) _gameAudio.SetActive(false); //turns off ambience and music
        if (_nextRoundPanel) _nextRoundPanel.SetActive(true);
        if (_nextRoundText)
        {
            _scrappyAnimator.SetBool("Happy", true);
            _nextRoundText.text = $"<size=90>Quota Met!</size>\n+{reward} Coins\nNext quota: {_quota}{_extra}";
            Playsfx(quotaMetSfx);
        }

        yield return new WaitForSecondsRealtime(_intermissionTime);

        ResourceEffect.Play(_coin, reward, _effectStart);
        if (_nextRoundPanel) _nextRoundPanel.SetActive(false);
        if (_quotaMetText) _quotaMetText.SetActive(false);
        if (_gameAudio) _gameAudio.SetActive(true); //re-enables ambience and music. Will restart to beginning
        Time.timeScale = 1f;
        _scrappyAnimator.SetBool("Happy", false);
        if (tutorial.tutorialIndex == 3) tutorial.UpdateTutorial(4); //show refresh shop tutorial
        if (_pauseButton) _pauseButton.SetActive(true);
        _quotaMet = false;

        StartNight();

        
        //_running = true;
    }

    public void SkipToDay()
    {
        StartDay();
        _dayEvent.Raise();
    }

    private void StartDay()
    {
        if (backgroundImage) backgroundImage.sprite = dayBackground;
        RuntimeManager.StudioSystem.setParameterByName("Time", 1); //FMOD Music Global Parameter
        if (_startDayButton) _startDayButton.SetActive(false);
        if (tutorial.tutorialIndex == 2) tutorial.UpdateTutorial(3); //update tutorial to 4-FirstDay
        _isNight = false;
        _dayEvent.Raise();
        _timeLeft = _currentRoundTime + Mathf.Max(_addedTime, 0f);      //edit to add time from Time Dialator
        _timeWarningText.text = "Day Started!";
        StartCoroutine(removeWarning(2));
        Playsfx(dayTimeSfx);
    }

    private void StartNight()
    {
        if (backgroundImage) backgroundImage.sprite = nightBackground;
        RuntimeManager.StudioSystem.setParameterByName("Time", 0); //FMOD Music Global Parameter
        if (_startDayButton) _startDayButton.SetActive(true);
        _isNight = true;
        _nightEvent.Raise();
        _timeLeft = _nightTime;
        _running = true;
        _timeWarningText.text = "Night Time";
        StartCoroutine(removeWarning(2));
    }

    public void Playsfx(EventReference sfx)
    {
        if (sfx.IsNull)
        {
            Debug.LogError("ERROR: [FMOD] Event not found.");
            return;
        }
        EventInstance instance = RuntimeManager.CreateInstance(sfx);
        instance.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(transform.position)); //added to prevent warnings
        RuntimeManager.PlayOneShot(sfx, transform.position);
    }

    public void AddCoins(int i){
        _resource.Add(_coin, i);
        
    }

    public void AddTime(float time)
    {
        if (time <= 0f) return;
        _addedTime += time;
    }

    public void RemoveTime(float time)
    {
        if (time <= 0f) return;
        _addedTime -= time;
    }

    public void SpawnGrandpa(){
        grandpaSpawner.GetComponent<GrandpaSpawner>().SpawnGrandpa();
    }
}