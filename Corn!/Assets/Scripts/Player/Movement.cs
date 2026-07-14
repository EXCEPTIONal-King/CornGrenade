using UnityEngine;
using UnityEngine.InputSystem;
//using Player.GameControls;

public class Movement : MonoBehaviour
{
    GameControls i;
    //InputSystem i;

    [SerializeField] float mov_speed;
    float x_speed = 0;
    float y_speed;

    //InputAction act;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        //i = new InputSystem();
        
        i = new GameControls();
        i.Gameplay.Enable();
        
      //  act = new InputAction();

        i.Gameplay.Left.started += Left;
        i.Gameplay.Right.started += Right;
        i.Gameplay.Left.canceled += Stop;
        i.Gameplay.Right.canceled += Stop;
        //input.Gameplay.Left.
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 translation = new Vector3(x_speed * Time.deltaTime, y_speed * Time.deltaTime, 0);
        //Debug.Log("Movement: " + translation);

        transform.Translate(translation);


    }

    public void onEnable()
    {
        
    }

    public void OnLeft (InputAction.CallbackContext context)
    {
        
    }

    public void OnRight (InputAction.CallbackContext context)
    {
        
    }

    public void Left(InputAction.CallbackContext context)
    {
        x_speed = -1 * mov_speed;   
        Debug.Log("Speed: " + x_speed);
    }

    public void Right(InputAction.CallbackContext context)
    {
        x_speed = mov_speed;
        Debug.Log("Speed: " + x_speed);

    }

    public void Stop(InputAction.CallbackContext context)
    {
        Debug.Log("stop!!!!!");
        x_speed = 0f;
    }

}
