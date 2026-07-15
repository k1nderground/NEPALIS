using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MovingScript : MonoBehaviour
{
    // Добавлено промежуточное состояние BrotherScared, чтобы логика не спамила в Update
    private enum CharacterState { Sleeping, GettingUp, GoingToToilet, InToilet, GoingBack, BrotherScared, Busted }

    [Header("Connections")]
    [SerializeField] private AudioSource src;
    [SerializeField] private HoldPhone holdPhone;
    [SerializeField] private UiSystem uiSystem;
    [SerializeField] private RoomLight roomLight;

    [Header("Sprites UI")]
    [SerializeField] private Sprite[] DaySprites;
    [SerializeField] private Sprite[] NightSprites;

    [Header("Character UI Components")]
    [SerializeField] private Image Father;
    [SerializeField] private Image Mother;
    [SerializeField] private Image Brother;

    [Header("Flags (Activity)")]
    [SerializeField] private bool isFatherActive = true;
    [SerializeField] private bool isMotherActive = true;
    [SerializeField] private bool isBrotherActive = true;

    [Header("Vars & Audio")]
    [SerializeField] private AudioClip[] audios; 
    // [0] - Отец встает, [1] - Смыв, [2] - Шаги Отца, [3] - Шаги Матери, [4] - Удивление Брата, [5] - Поимка (Свет)

    [Header("Positions (RectTransform UI)")]
    [SerializeField] private RectTransform bedPosFather; 
    [SerializeField] private RectTransform bedPosMother;
    [SerializeField] private RectTransform bedPosBrother;
    [SerializeField] private RectTransform doorPos;   
    [SerializeField] private RectTransform toiletPos; 

    [Header("Balance Settings")]
    [SerializeField] private float minToiletTime = 3f;
    [SerializeField] private float maxToiletTime = 8f;
    [SerializeField] float speed = 200f; 
    [SerializeField] float eventCheckInterval = 10f;
    [SerializeField] private float loseDelay = 2.5f; 

    private Image currentCharacter;
    private CharacterState currentState = CharacterState.Sleeping;
    private Vector2 currentTargetPos;
    private Vector2 currentHomePos;

    private float eventTimer = 0f;
    private float getUpTimer = 0f;
    private float toiletTimer = 0f;
    private float currentToiletDuration = 0f;

    void Start()
    {
        UpdateSprites();
    }

    void Update()
    {
        UpdateSprites();

        if (currentState == CharacterState.Sleeping)
        {
            eventTimer += Time.deltaTime;
            if (eventTimer >= eventCheckInterval)
            {
                eventTimer = 0f;
                TryChooseCharacter();
            }
        }

        switch (currentState)
        {
            case CharacterState.GettingUp:
                HandleGettingUp();
                break;

            case CharacterState.GoingToToilet:
                MoveCharacter(currentTargetPos);
                ControlAudioVolume(); 
                CheckLoseCondition(); 
                if (ReachedDestination(currentTargetPos))
                {
                    StartToiletStay();
                }
                break;

            case CharacterState.InToilet:
                HandleToiletStay();
                break;

            case CharacterState.GoingBack:
                MoveCharacter(currentHomePos);
                ControlAudioVolume(); 
                
                // Проверяем брата на обратном пути
                if (currentCharacter == Brother && holdPhone.isHolding)
                {
                    TriggerBrotherScared();
                }
                else
                {
                    CheckLoseCondition(); 
                }

                if (ReachedDestination(currentHomePos))
                {
                    ResetToSleep();
                }
                break;

            case CharacterState.BrotherScared:
            case CharacterState.Busted:
                // В этих состояниях Update ничего не делает с персонажами, ждем окончания корутин
                break;
        }
    }

    void ControlAudioVolume()
    {
        if (currentCharacter == null || doorPos == null || !src.isPlaying) return;

        float distanceToDoor = Mathf.Abs(currentCharacter.rectTransform.anchoredPosition.x - doorPos.anchoredPosition.x);
        float maxAudibleDistance = 800f; 
        float newVolume = 1f - Mathf.Clamp01(distanceToDoor / maxAudibleDistance);

        src.volume = newVolume;
    }

    void UpdateSprites()
    {
        if (roomLight == null) return;
        Sprite[] activeSet = roomLight.isLightOn() ? DaySprites : NightSprites;

        if (Father != null && activeSet.Length > 0) Father.sprite = activeSet[0];
        if (Mother != null && activeSet.Length > 1) Mother.sprite = activeSet[1];
        if (Brother != null && activeSet.Length > 2) Brother.sprite = activeSet[2];
    }

    void TryChooseCharacter()
    {
        List<Image> available = new List<Image>();
        if (isFatherActive) available.Add(Father);
        if (isMotherActive) available.Add(Mother);
        if (isBrotherActive) available.Add(Brother);

        if (available.Count == 0) return;

        currentCharacter = available[Random.Range(0, available.Count)];
        
        if (currentCharacter == Father) currentHomePos = bedPosFather != null ? bedPosFather.anchoredPosition : Father.rectTransform.anchoredPosition;
        if (currentCharacter == Mother) currentHomePos = bedPosMother != null ? bedPosMother.anchoredPosition : Mother.rectTransform.anchoredPosition;
        if (currentCharacter == Brother) currentHomePos = bedPosBrother != null ? bedPosBrother.anchoredPosition : Brother.rectTransform.anchoredPosition;

        StartGettingUp();
    }

    void StartGettingUp()
    {
        currentState = CharacterState.GettingUp;
        getUpTimer = 0f;

        if (currentCharacter == Father && audios.Length > 0)
        {
            src.volume = 1f; 
            src.PlayOneShot(audios[0]); 
        }
    }

    void HandleGettingUp()
    {
        getUpTimer += Time.deltaTime;
        if (getUpTimer >= 5f)
        {
            getUpTimer = 0f;
            currentState = CharacterState.GoingToToilet;
            currentTargetPos = toiletPos.anchoredPosition;

            if (currentCharacter == Father && audios.Length > 2) { src.clip = audios[2]; src.loop = true; src.Play(); }
            if (currentCharacter == Mother && audios.Length > 3) { src.clip = audios[3]; src.loop = true; src.Play(); }
        }
    }

    void MoveCharacter(Vector2 target)
    {
        currentCharacter.rectTransform.anchoredPosition = Vector2.MoveTowards(
            currentCharacter.rectTransform.anchoredPosition, 
            target, 
            speed * Time.deltaTime
        );
    }

    bool ReachedDestination(Vector2 target)
    {
        return Vector2.Distance(currentCharacter.rectTransform.anchoredPosition, target) < 0.5f;
    }

    void StartToiletStay()
    {
        src.loop = false; 
        src.Stop();       

        currentState = CharacterState.InToilet;
        toiletTimer = 0f;
        currentToiletDuration = Random.Range(minToiletTime, maxToiletTime);
    }

    void HandleToiletStay()
    {
        toiletTimer += Time.deltaTime;
        if (toiletTimer >= currentToiletDuration)
        {
            src.volume = 0.8f; 
            if (audios.Length > 1) src.PlayOneShot(audios[1]); 

            currentState = CharacterState.GoingBack;

            if (currentCharacter == Father && audios.Length > 2) { src.clip = audios[2]; src.loop = true; src.Play(); }
            if (currentCharacter == Mother && audios.Length > 3) { src.clip = audios[3]; src.loop = true; src.Play(); }
        }
    }

    void CheckLoseCondition()
    {
        if (doorPos == null) return;
        
        float distanceToDoor = Mathf.Abs(currentCharacter.rectTransform.anchoredPosition.x - doorPos.anchoredPosition.x);
        
        if (distanceToDoor < 15f && holdPhone.isHolding)
        {
            if (currentCharacter == Brother)
            {
                TriggerBrotherScared();
            }
            else 
            {
                StartCoroutine(LoseSequence());
            }
        }
    }

    // Изолированный запуск испуга Брата
    void TriggerBrotherScared()
    {
        currentState = CharacterState.BrotherScared; // Не дает вызывать метод повторно
        src.loop = false;
        src.Stop(); // Мгновенно тушим старые звуки/шаги
        
        StartCoroutine(WakeUpMotherWithDelay());
    }

    IEnumerator LoseSequence()
    {
        currentState = CharacterState.Busted;
        src.loop = false;
        src.Stop();

        if (!roomLight.isLightOn())
        {
            if (audios.Length > 5) src.PlayOneShot(audios[5]);
            roomLight.turnLight(); 
            if (holdPhone != null) holdPhone.dropPhone();
        }

        yield return new WaitForSeconds(loseDelay);
        uiSystem.showLose();
    }

    IEnumerator WakeUpMotherWithDelay()
    {
        // Включаем звук испуга/удивления на полную громкость
        src.volume = 1f;
        if (audios.Length > 4) src.PlayOneShot(audios[4]);

        // Убираем брата обратно на кровать
        if (bedPosBrother != null) Brother.rectTransform.anchoredPosition = bedPosBrother.anchoredPosition;

        // Ждем, пока звук полностью доиграет (поставь точную длину аудиофайла удивления, например 1.5 - 2 секунды)
        yield return new WaitForSeconds(1.8f); 

        // Переключаемся на маму
        currentCharacter = Mother;
        currentHomePos = bedPosMother != null ? bedPosMother.anchoredPosition : Mother.rectTransform.anchoredPosition;
        
        // Запускаем фазу подъема матери
        StartGettingUp();
    }

    void ResetToSleep()
    {
        src.loop = false;
        src.Stop();

        currentState = CharacterState.Sleeping;
        currentCharacter = null;
        eventTimer = 0f;
    }
}