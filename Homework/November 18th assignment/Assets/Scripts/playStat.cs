using UnityEngine;

[CreateAssetMenu(fileName = "playStat", menuName = "Scriptable Objects/PlayerStats")]
public class playStat : ScriptableObject
{
   [SerializeField] public float speed = 5f;
   [SerializeField] public float jumpHeight = 2f;
   [SerializeField] public float gravity = -9.81f;

public float getSpeed()
{
    return speed;
}
public float getJumpHeight()
{
    return jumpHeight;
}
public float getGravity()
{
    return gravity;
}
}