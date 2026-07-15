using UnityEngine;
using UnityEngine.UI;

public class HappinesSystem : MonoBehaviour
{
    [SerializeField] int Happiness;
    [SerializeField] int HappinessNeed;
    [SerializeField] Game game;
    [SerializeField] Image progressBar;
    [SerializeField] bool isWin;
    
    [Header("Настройки плавности")]
    [SerializeField] float lerpSpeed = 5f; 
    private float targetFillAmount = 0f;
    void Start()
    {
        // В начале игры ставим шкалу в актуальное положение без анимации
        targetFillAmount = (float)Happiness / HappinessNeed;
        progressBar.fillAmount = targetFillAmount;
        isWin = false;
    }

    public void AddHappiness(int amount)
    {
        Happiness += amount;
        
        // Вместо того чтобы сразу менять fillAmount, мы просто перезаписываем цель (target)
        targetFillAmount = Mathf.Clamp01((float)Happiness / HappinessNeed);
        
        Debug.Log("Happiness = " + Happiness);
    }

    void Update()
    {
        progressBar.fillAmount = Mathf.Lerp(progressBar.fillAmount, targetFillAmount, Time.deltaTime * lerpSpeed);

        if (Happiness >= HappinessNeed && !isWin)
        {
            game.win();
            isWin = true;
        }
    }
}