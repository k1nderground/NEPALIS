using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HoldPhone : MonoBehaviour
{
    [Header("Connections")]
    [SerializeField] HappinesSystem happinesSystem;
    [SerializeField] Game game;
    [SerializeField] RoomLight roomLight;
    [SerializeField] Animator anim;

    [Header("Variables")]
    [SerializeField] float HoldingTime;
    [SerializeField] float HoldingOnce;
    [SerializeField] public bool isHolding;
    [SerializeField] bool isAvailable;

    [Header("Roll Settings")]
    [SerializeField] Sprite[] sprites;
    private int[] weights; // Теперь заполняется автоматически в коде, в Инспекторе не нужен!
    [SerializeField] Image Phone;
    [SerializeField] int HappinessAmount = 0; // Общее кол-во срабатываний

    [Space]
    [SerializeField] int triggersUntilWeightsReroll = 5; // Через сколько получений счастья рандомятся веса
    private int currentTriggersCount = 0;               // Счётчик срабатываний
    private int currentSpriteIndex = 0;                 // Индекс текущей картинки на телефоне

    [Header("Reroll Button")]
    [SerializeField] Button rerollButton;           
    [SerializeField] float rerollCooldown = 5f;     
    private bool isRerollReady = true;

    [Header("Animation Settings")]
    [SerializeField] float animationSpeed = 2f; 
    private float currentPhoneState = 0f;       

    void Start(){
        HoldingTime = 0f;
        isAvailable = true;
        currentPhoneState = 0f;

        // Инициализируем массив весов по размеру массива спрайтов
        if (sprites.Length > 0) {
            weights = new int[sprites.Length];
            RandomizeAllWeights(); // Первичное распределение весов
            SelectRandomSprite();  // Выбираем стартовую картинку
        } else {
            Debug.LogError("Массив спрайтов пуст! Добавь картинки в инспекторе.");
        }
    }

    void Update(){
        if(isAvailable){
            if(Input.GetKeyDown(KeyCode.Space)){
                RaisePhone();
            }
            
            if(Input.GetKeyUp(KeyCode.Space)){
                LowerPhone();
            }

            if(isHolding && currentPhoneState >= 1f){
                HoldingTime += Time.deltaTime;

                if(HoldingTime >= HoldingOnce){
                    // Берем текущий вес картинки, который мог измениться в процессе игры
                    int happinessReward = weights[currentSpriteIndex];
                    
                    if (happinessReward > 0) {
                        happinesSystem.AddHappiness(happinessReward); 
                    }

                    HappinessAmount++;
                    currentTriggersCount++;
                    HoldingTime = 0f;

                    // Если лимит превышен — перетасовываем ВЕСА, а не картинку
                    if (currentTriggersCount >= triggersUntilWeightsReroll) {
                        RandomizeAllWeights();
                        currentTriggersCount = 0;
                        Debug.Log("⚠️ Веса картинок изменились! Текущая картинка теперь дает: " + weights[currentSpriteIndex]);
                    }
                }
            }
        }

        float targetState = isHolding ? 1f : 0f;
        currentPhoneState = Mathf.MoveTowards(currentPhoneState, targetState, Time.deltaTime * animationSpeed);
        anim.SetFloat("PhoneState", currentPhoneState);
    }

    // Метод, который полностью рандомит веса (от 0 до 3) для каждого спрайта
    private void RandomizeAllWeights() {
        for (int i = 0; i < weights.Length; i++) {
            weights[i] = Random.Range(0, 4); // Random.Range для int не включает верхнюю границу, выдаст 0, 1, 2 или 3
        }
    }

    // Смена картинки (для старта и для кнопки реролла)
    private void SelectRandomSprite() {
        if (sprites.Length == 0) return;

        currentSpriteIndex = Random.Range(0, sprites.Length);
        Phone.sprite = sprites[currentSpriteIndex];
    }

    // Метод для UI-кнопки ручного реролла (меняет картинку игроку)
    public void OnRerollButtonClick() {
        if (!isRerollReady || !isAvailable) return;

        SelectRandomSprite();
        StartCoroutine(RerollCooldownRoutine());
    }

    private IEnumerator RerollCooldownRoutine() {
        isRerollReady = false;
        if (rerollButton != null) rerollButton.interactable = false;

        yield return new WaitForSeconds(rerollCooldown);

        isRerollReady = true;
        if (rerollButton != null) rerollButton.interactable = true;
    }

    public void RaisePhone(){
        if(!isAvailable) return;
        isHolding = true;
    }

    public void LowerPhone(){
        if(!isHolding) return; 
        isHolding = false;
        HoldingTime = 0f; 
    }

    public void dropPhone(){
        isAvailable = false;
        isHolding = false;
        HoldingTime = 0f;
    }
}