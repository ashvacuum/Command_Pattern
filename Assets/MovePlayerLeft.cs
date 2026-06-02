using UnityEngine;

public class MovePlayerLeft : ICommand
{
    private PlayerController player;

    public MovePlayerLeft(PlayerController player)
    {
        this.player = player;
    }
    public void Execute()
    {
        player.MoveLeft();
    }
}
