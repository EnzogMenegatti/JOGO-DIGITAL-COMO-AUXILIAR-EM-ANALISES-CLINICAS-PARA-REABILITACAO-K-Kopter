using System;
using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class LanderController : MonoBehaviour
{
    private const float GRAVITY_SCALE = 0.1f;
    public static LanderController Instance {get; private set;}//Singleton, estou definindo que essa classe é estatica (Não existe instancias dela, apenas ela) e estanciando ela dentro da propria classe uma unica vez
    [SerializeField] float force = 100f;
    [SerializeField] float forceXY = 15f;
    [SerializeField] private Rigidbody2D landerRigidbody2D;
    [SerializeField] private FuelController fuelController;
    [SerializeField] private ManagerAPI managerAPI;
    [SerializeField] private ArduinoManeger arduinoManager;
    [SerializeField] private float facing;
    [SerializeField] private Animator animator;
    [SerializeField] private float deadZoneX = 0.1f;
    [SerializeField] private float deadZoneY = 0.1f;

    public event EventHandler onUpForce;
    public event EventHandler onLeftForce;
    public event EventHandler onRightForce;
    public event EventHandler<onStateChangedEventArgs> onStateChanged;
    public class onStateChangedEventArgs : EventArgs
    {
        public PlayerState state;
    }
    private PlayerState playerState;
    public enum PlayerState
    {
        WaitingForStart,
        Start,
    }
    private void Awake()
    {   
        Instance = this;
        landerRigidbody2D = GetComponent<Rigidbody2D>();
        fuelController = GetComponent<FuelController>();
        managerAPI = GetComponent<ManagerAPI>();
        arduinoManager = GetComponent<ArduinoManeger>();

        playerState = PlayerState.WaitingForStart;
    }

    private void FixedUpdate(){
        switch(playerState){
            default:
            case PlayerState.WaitingForStart:
                if(Keyboard.current.upArrowKey.isPressed || Keyboard.current.leftArrowKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                {
                    this.landerRigidbody2D.gravityScale = GRAVITY_SCALE;
                    playerState = PlayerState.Start;
                    onStateChanged?.Invoke(this, new onStateChangedEventArgs{
                    state = playerState,
                    });
                }
            break;
            case PlayerState.Start:
                bool hasFuel = FuelController.Instance.CurrentFuel > 0;
                if (hasFuel){
                if(Keyboard.current.upArrowKey.isPressed || Keyboard.current.leftArrowKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                {
                    fuelController.FuelDepletion();
                    animator.SetBool("IsMoving", true);
                }
                if (Keyboard.current.upArrowKey.isPressed || ArduinoManeger.Y > deadZoneY)
                {
                    landerRigidbody2D.AddForce(force * transform.up * Time.deltaTime);
                    onUpForce?.Invoke(this, EventArgs.Empty);
                }
                if (Keyboard.current.leftArrowKey.isPressed || ArduinoManeger.X < -deadZoneX)
                {
                    landerRigidbody2D.AddForce(forceXY * -1 * transform.right * Time.deltaTime);
                    onLeftForce?.Invoke(this, EventArgs.Empty);
                }
                if (Keyboard.current.rightArrowKey.isPressed || ArduinoManeger.X > deadZoneX)
                {
                    landerRigidbody2D.AddForce(forceXY * transform.right * Time.deltaTime);
                    onRightForce?.Invoke(this, EventArgs.Empty);
                }
                }
            break;
        }
    }

    public float ReturnSpeed()
    {
        return LanderController.Instance.landerRigidbody2D.linearVelocityX;
    }
}
