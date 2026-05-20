using UnityEngine;

public class FishStand : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private bool playerNear = false;
    public GameObject FishUI;
    public bool UIActive = false;
    public PlayerMovement playerMovement;
    public FishUIManager uIManager;
    public GameManager gameManager;
    public string fishName;
    public Sprite fishSprite;

    void Start()
    {
        FishUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
        
    {
        if (playerNear && Input.GetKeyDown(KeyCode.E) && !UIActive)
        { 
            OpenUi();
        }

        else if (playerNear && Input.GetKeyDown(KeyCode.E) && UIActive)
        {
            FishUI.SetActive(false);
            UIActive = false;
            playerMovement.can_move = true;
        }

       
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        playerNear = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        playerNear = false;
    }

    public void CheckFish()
    {
        Debug.Log("Clicou em " + fishName);
        Debug.Log("Alvo " + gameManager.currentTargetFish);

        if (fishName.Trim().ToLower() == gameManager.currentTargetFish.Trim().ToLower())
        {
            Debug.Log("Acertou");
            gameManager.AddScore();
            gameManager.ChooseRandomFish();
            
        }
        else
        {
            Debug.Log("Errou");
        }
    }

    public void OpenUi()
    {
        uIManager.currentStand = this;

        FishUI.SetActive(true);

        UIActive = true;

        playerMovement.can_move = false;

        uIManager.ShowFish(fishName, fishSprite);
    }

    public void CatchFish()
    {
        CheckFish();
        FishUI.SetActive(false);
        UIActive = false;
        playerMovement.can_move = true;
    }

    public void CloseUI()
    {
        FishUI.SetActive(false);

        UIActive = false;   

        playerMovement.can_move = true;
    }


}

