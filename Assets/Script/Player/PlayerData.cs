using UnityEngine;

[CreateAssetMenu(menuName = "Game/PlayerData")]
public class PlayerData : ScriptableObject
{
    public float moveSpeed; // 地上移動速度
    public float jumpPower; //ジャンプ力
    public float jumpCutRate; //ボタンを離したときに上昇速度に掛ける率
    public float wallSlideSpeed; //壁ずり時の落下スピード
    public float wallHopPowerX; //壁キック時の横移動速度
    public float wallHopPowerY; //壁キック時の上昇速度
    public float wallKickPowerX; //遠くへの壁キック時の横移動速度
    public float wallKickPowerY; //遠くへの壁キック時の上昇速度
    public float groundAccel; //地上加速度
    public float airAccel; //空中加速度
}
