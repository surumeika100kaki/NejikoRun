using UnityEngine;

public class NejikoDate : MonoBehaviour
{
    [SerializeField] private float _nejikoMoveSpeed = 1.0f;    //移動速度
    [SerializeField] private float _nejikoJunpSpeed = 2.0f;   //ジャンプスピード（値が大きくなれば遅くなる）
    [SerializeField] private float _nejikoJunpHeight = 2.5f;  //ジャンプ高さ
    [SerializeField] private float _nejikoFallSpeed = 10;     //落下速度
    [SerializeField] private int _nejikoLife = 3;
    [SerializeField] private bool _isNejikoHit = false;             //ねじ子がヒット中か

    public void LifeDamager()
    {
        _nejikoLife = _nejikoLife - 1;
        _isNejikoHit = true;
        Debug.Log($"残基{_nejikoLife}");
    }
    public int GetNejikoLife()
    {
        return _nejikoLife;
    }
    public float GetNejikoSpeed()
    {
        return _nejikoMoveSpeed;
    }
    public float GetNejikoJunpSpeed()
    {
        return _nejikoJunpSpeed;
    }
    public float GetNejikoJunpHeight()
    {
        return _nejikoJunpHeight;
    }
    public float GetNejikoFallSpeed()
    {
        return _nejikoFallSpeed;
    }
    public bool GetIsNejikoHit()
    {
        return _isNejikoHit;
    }
    public void EndIsNejikoHit()
    {
        _isNejikoHit = false;
    }
}
