using UnityEngine;

public class JumpCommand : ICommand
{
    PlayerController player;

    public JumpCommand(PlayerController player)
    {
        this.player = player;
    }
    public void Execute()
    {
        player.Jump();
    }
}
