using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{   
    public static ScoreManager Instance {get; private set;}
   
    float time;
    int score;
    bool isTimeEnable;
    [SerializeField] private ColliderTriggerScript colliderTriggerScript;
    [SerializeField] private CollisionScript collisionScript;

    private void Awake()
    {  
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        if(isTimeEnable)
        {
            time += Time.deltaTime;
        }
    }

    private void OnEnable()
    {
        if (colliderTriggerScript != null) 
            colliderTriggerScript.onPickUp += Collider_onPickup;
            
        if (collisionScript != null) 
            collisionScript.onLanded += Collision_onLanded;
    }

    private void Start()
    {     
        if (LanderController.Instance != null) 
            LanderController.Instance.onStateChanged += Lander_onStateChanged;
    }

    private void OnDisable() 
    {
        if (colliderTriggerScript != null) 
            colliderTriggerScript.onPickUp -= Collider_onPickup;
            
        if (collisionScript != null) 
            collisionScript.onLanded -= Collision_onLanded;
            
        if (LanderController.Instance != null) 
            LanderController.Instance.onStateChanged -= Lander_onStateChanged;
    }

    public void Lander_onStateChanged(object sender, LanderController.onStateChangedEventArgs e){
        isTimeEnable = e.state == LanderController.PlayerState.Start;
    }

    public void Collider_onPickup(object sender, ColliderTriggerScript.OnPickUpEventArgs e)
    {
        AddScore(e.coinValue);
        Debug.Log("Moeda pega! Valor: " + e.coinValue);
    }

    public void Collision_onLanded(object sender, CollisionScript.OnLandedEventArgs e)
    {
        AddScore(e.score); 
        
        Debug.Log("Pouso concluído! Score Atualizado: " + score);

        isTimeEnable = false; 

        if (e.landingTypes == CollisionScript.LandingTypes.Sucess)
        {
            FinalizarPartida(score);
        }
    }

    public void AddScore(int addScoreAmmount)
    {
        score += addScoreAmmount;
    }

    public int ReturnScore()
    {
        return score;
    } 

    public float ReturnTime()
    {
        return time;
    }

    public void FinalizarPartida(int pontuacaoFinal)
    {
        string idDaFase = SceneManager.GetActiveScene().name;

        Debug.Log($"Salvando score no Firebase... Fase: {idDaFase} | Score: {pontuacaoFinal}");

        FirebaseManager firebase = Object.FindFirstObjectByType<FirebaseManager>();
        if (firebase != null)
        {
            firebase.SaveGameScore(pontuacaoFinal, idDaFase);
        }
        else
        {
            Debug.LogError("FirebaseManager não encontrado na cena para salvar o Score!");
        }
    }
}