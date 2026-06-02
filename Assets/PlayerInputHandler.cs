using System.Collections.Generic;
using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    public PlayerController player;

    private ICommand moveLeftCommand;   
    private ICommand moveRightCommand;   
    private ICommand jumpCommand;   
    private ICommand attackCommand;   

    public List<ICommand> moves = new List<ICommand>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveLeftCommand = new MovePlayerLeft(player);
        moveRightCommand = new MovePlayerRight(player);
        jumpCommand = new JumpCommand(player);
        attackCommand = new AttackCommand(player);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpCommand.Execute();
            moves.Add(jumpCommand);
        }
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            attackCommand.Execute();
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            moveLeftCommand.Execute();
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            moveRightCommand.Execute();
        }
    }
}
