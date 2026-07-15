using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using YG;
using TMPro;

public class level5script : MonoBehaviour
{
   [Header("Connections")]
   [SerializeField] Animator sAnim;
   [SerializeField] Animator lAnim;
   [SerializeField] Animator rAnim;
   [SerializeField] Game game;
   [SerializeField] HoldPhone p;

   [Header("GameObjects")]
   [SerializeField] GameObject suka;
   [SerializeField] GameObject scaryPanel;

   [SerializeField] GameObject ArrowLeft;
   [SerializeField] GameObject ArrowRight;
   [SerializeField] GameObject ArrowUp;
   [SerializeField] GameObject ArrowDown;
   [SerializeField] GameObject DownText;

   [SerializeField] GameObject LeftHand;
   [SerializeField] GameObject RightHand;

   [SerializeField] Image progressBar;

   [Header("Keys")]
   [SerializeField] KeyCode up;
   [SerializeField] KeyCode down;
   [SerializeField] KeyCode left;
   [SerializeField] KeyCode right;

   [Header("Sounds")]
   [SerializeField] AudioSource src;
   [SerializeField] AudioSource src2;
   [SerializeField] AudioClip[] sounds;

   [Header("Variables")]
   [SerializeField] float saveTimer = 0f;
   [SerializeField] float cooldownTimer = 0f;
   [SerializeField] bool isOnCD = false;
   [SerializeField] bool isAttacking = false;
   [SerializeField] bool isLose = false;
   [SerializeField] string direction;
   [SerializeField] int amount;
   [SerializeField] float waitTimer = 0f;
   [SerializeField] float waitTime;
   [SerializeField] float lerpSpeed = 5f; 
   private float targetFillAmount = 0f;

   // Dialogues

   [Header("Dialogues")]
   [SerializeField] TMP_Text text;
   [SerializeField] GameObject dialoguePanel;
   [SerializeField] string[] lines;
   [SerializeField] bool isFinished;
   [SerializeField] int currentLine;
   [SerializeField] float textSpeed = 0.05f;
   [SerializeField] bool isTriggered;

   private Coroutine typingCoroutine;

   void Start(){
        DownText.SetActive(false);
        amount = 0;
        targetFillAmount = 0f;
        if(progressBar != null) progressBar.fillAmount = 0f;

        isTriggered = false;
        currentLine = 0;
        scaryPanel.SetActive(false);
        suka.SetActive(false);
        LeftHand.SetActive(false);
        RightHand.SetActive(false);

        dialoguePanel.SetActive(false);

        if(YG2.envir.isMobile || YG2.envir.isTablet){
            SetMobileArrowsActive(true);
        }
        else{
            SetMobileArrowsActive(false);
        }
   }

   void Update(){
        // Плавное движение ползунка к цели
        if (progressBar != null) {
            progressBar.fillAmount = Mathf.MoveTowards(progressBar.fillAmount, targetFillAmount, Time.deltaTime * lerpSpeed);
        }

        // Логика кулдауна между атаками
        if(isOnCD){
            cooldownTimer += Time.deltaTime;
            if(cooldownTimer > 2f){
                isOnCD = false;
                cooldownTimer = 0f;
                checkWin(); 
            }
        }

        // Логика таймера на реакцию игрока
        if(isAttacking && !isLose){
            saveTimer += Time.deltaTime;
            
            CheckPCInput();

            if(saveTimer > 1f){
                isLose = true;
                StartCoroutine(loseAnim());
            }
        }

        // Таймер до начала хоррор-сцены
        if(!isTriggered)
        {
            if(waitTimer < waitTime){
                waitTimer += Time.deltaTime;
            }
            else{
                isTriggered = true; 
                StartCoroutine(scary());
            }
        }
   }
   
   void CheckPCInput(){
        if (direction == "l" && Input.GetKeyDown(left)){
            FightBack();
        }
        else if (direction == "r" && Input.GetKeyDown(right)){
            FightBack();
        }
        else if (direction == "u" && Input.GetKeyDown(up)){
            FightBack();
        }
        else if (direction == "d" && Input.GetKeyDown(down)){ 
            FinalWinHit();
        }
   }

   void Attack(){
        sAnim.Play("jumpscare");
        src.PlayOneShot(sounds[5]);
        src2.clip = sounds[2];
        src2.volume = 1.0f;
        src2.Play();
        isOnCD = true; 
   }

   // ВЕРНУЛ НАПРАВЛЕНИЯ КАК БЫЛО У ТЕБЯ:
   void AttackLeft(){
        src.PlayOneShot(sounds[4]);
        saveTimer = 0f;
        direction = "r"; // Относительно монстра
        isAttacking = true;
        LeftHand.SetActive(true);
        ArrowRight.SetActive(true); 
        lAnim.Play("Attack1");
   }

   void AttackRight(){
        src.PlayOneShot(sounds[4]);
        saveTimer = 0f;
        direction = "l"; // Относительно монстра
        isAttacking = true;
        RightHand.SetActive(true); 
        ArrowLeft.SetActive(true); 
        rAnim.Play("Attack2");
   }

   void AttackBoth(){
        src.PlayOneShot(sounds[4]);
        saveTimer = 0f;
        direction = "u";
        isAttacking = true;
        LeftHand.SetActive(true); 
        RightHand.SetActive(true); 
        ArrowUp.SetActive(true); 
        lAnim.Play("Attack1");
        rAnim.Play("Attack2");
   }

   void finishHim(){
        if(YG2.envir.isMobile || YG2.envir.isTablet){
        DownText.SetActive(true);
        }
        src.PlayOneShot(sounds[4]);
        saveTimer = 0f;
        direction = "d";
        isAttacking = true;
        LeftHand.SetActive(true); 
        RightHand.SetActive(true);
        ArrowDown.SetActive(true); 
        lAnim.Play("Attack1");
        rAnim.Play("Attack2");
   }

   void FightBack(){
        src.PlayOneShot(sounds[3]);
        isAttacking = false;
        saveTimer = 0f;
        isOnCD = true; 
        amount++;
        
        // Шкала теперь плавно заполняется до финала (всего 25 шагов до победы)
        targetFillAmount = Mathf.Clamp01((float)amount / 25f);

        LeftHand.SetActive(false);
        RightHand.SetActive(false);

        if(!(YG2.envir.isMobile || YG2.envir.isTablet)){
            SetMobileArrowsActive(false);
        }
   }

   void FinalWinHit(){
        src.PlayOneShot(sounds[3]);
        isAttacking = false;
        amount++;
        targetFillAmount = 1f; // Полная шкала при финальном ударе
        if(progressBar != null) progressBar.fillAmount = 1f;

        LeftHand.SetActive(false);
        RightHand.SetActive(false);
        SetMobileArrowsActive(false);

        StartCoroutine(winAnim());
   }

   void checkWin(){
        if(amount < 24){ // 24 обычных удара, а 25-й — финал
            int i = Random.Range(0, 3);
            switch(i){
                case 0: AttackLeft(); break;
                case 1: AttackRight(); break;
                case 2: AttackBoth(); break;
            }
        }
        else{
            finishHim(); 
        }
   }

   IEnumerator loseAnim(){
        isAttacking = false;
        isOnCD = false;

        SetMobileArrowsActive(false);
        LeftHand.SetActive(false);
        RightHand.SetActive(false);
        
        sAnim.Play("kill");
        yield return new WaitForSeconds(0.15f); 
        game.lose(); 
   }

   IEnumerator winAnim(){
        isAttacking = false;
        isOnCD = false;

        SetMobileArrowsActive(false);
        LeftHand.SetActive(false);
        RightHand.SetActive(false);
        
        sAnim.Play("death");
        yield return new WaitForSeconds(2f); 
        src.PlayOneShot(sounds[6]);
        yield return new WaitForSeconds(1f); 
        game.win();
   }

   void SetMobileArrowsActive(bool active){
        ArrowDown.SetActive(active);
        ArrowUp.SetActive(active);
        ArrowLeft.SetActive(active);
        ArrowRight.SetActive(active);
   }

   // Mobile support
   public void leftHandle(){
        if(direction == "l" && isAttacking){
            FightBack();
        }
   }

   public void rightHandle(){
        if(direction == "r" && isAttacking){
            FightBack();
        }
   }

   public void upHandle(){
        if(direction == "u" && isAttacking){
            FightBack();
        }
   }

   public void downHandle(){
        if(direction == "d" && isAttacking){
            FinalWinHit(); 
        }
   }

   public void skipDialogue(){
        if(isFinished){
            nextDialogue();
        }
        else if(!isFinished){
            writeAll();
        }
        
        if(isFinished && currentLine == lines.Length){
            endDialogue();
        }
   }

   void showDialogue(){
        currentLine = 0;
        isFinished = false;
        dialoguePanel.SetActive(true);
        write();
   }

   public void nextDialogue(){
        if (currentLine < lines.Length - 1)
        {
            currentLine++;
            write();
        }
        else
        {
            endDialogue();
        }
   }

   void writeAll(){
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        text.text = lines[currentLine];
        isFinished = true; 
   }

   void endDialogue(){
        dialoguePanel.SetActive(false);
        isFinished = true;
        StartCoroutine(scary2());
   }

   void write(){
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        isFinished = false; 
        typingCoroutine = StartCoroutine(TypeText());
   }

   IEnumerator TypeText()
   {
        text.text = "";
        foreach (char letter in lines[currentLine].ToCharArray())
        {
            text.text += letter;
            yield return new WaitForSeconds(textSpeed);
        }
        isFinished = true;
        typingCoroutine = null;
   }

   IEnumerator scary(){
        src.PlayOneShot(sounds[0]);
        yield return new WaitForSeconds(3);
        p.dropPhone();
        showDialogue();
   }

   IEnumerator scary2(){
        suka.SetActive(true);
        scaryPanel.SetActive(true);
        src.PlayOneShot(sounds[1]);
        yield return new WaitForSeconds(2);
        Attack();
   }
}