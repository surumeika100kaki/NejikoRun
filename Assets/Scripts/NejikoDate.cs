using UnityEngine;

public class NejikoDate : MonoBehaviour
{
    [SerializeField] private float _nejikoMoveSpeed = 1.0f;    //移動速度
    [SerializeField] private float _nejikoJunpSpeed = 2.0f;   //ジャンプスピード（値が大きくなれば遅くなる）
    [SerializeField] private float _nejikoJunpHeight = 2.5f;  //ジャンプ高さ
    [SerializeField] private float _nejikoFallSpeed = 10;     //落下速度
    [SerializeField] private int _nejikoLife = 3;
    [SerializeField] private bool _isNejikoMove = true;       //ねじ子が移動中か
    private NejikoAnimator _nejikoAnimator;
    private void Start()
    {
        _nejikoAnimator = GetComponent<NejikoAnimator>();
    }
    public NejikoAnimator GetNejikoAnimator()
    {
        return _nejikoAnimator;
    }

    public void LifeDamager()//ねじ子の残機を減らす
    {
        _nejikoLife = _nejikoLife - 1;
        Debug.Log($"残機：{_nejikoLife}");
    }
    public int GetNejikoLife()//ねじ子の残機を返す
    {
        return _nejikoLife;
    }
    public float GetNejikoSpeed()//ねじ子の移動速度を返す
    {
        return _nejikoMoveSpeed;
    }
    public float GetNejikoJumpSpeed()//ねじ子のジャンプスピードを返す
    {
        return _nejikoJunpSpeed;
    }
    public float GetNejikoJumpHeight()//ねじ子のジャンプ高さを返す
    {
        return _nejikoJunpHeight;
    }
    public float GetNejikoFallSpeed()//ねじ子の落下速度を返す
    {
        return _nejikoFallSpeed;
    }
    public bool GetIsNejikoMove()//ねじ子が移動可能かどうかを返す
    {
        return _isNejikoMove;
    }
    public void NejikoMoveStateChange()//ねじ子が移動可能状態にする
    {
        _isNejikoMove = !_isNejikoMove;
    }
}
