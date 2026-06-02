using UnityEngine;

public class AttackCommand : ICommand
{
    PlayerController player;
    public AttackCommand(PlayerController player)
    {
        this.player = player;
    }
    public void Execute()
    {
        player.Attack();
    }
}
