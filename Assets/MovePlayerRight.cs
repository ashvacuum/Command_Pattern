using UnityEngine;

public class MovePlayerRight : ICommand
{
    private PlayerController player;

    public MovePlayerRight(PlayerController player)
    {
        this.player = player;
    }
    public void Execute()
    {
        player.MoveRight();
    }
}
