using System.Collections;
using UnityEngine;

public class NejikoMove : MonoBehaviour
{
    [SerializeField] private PlayerInput _playerInput = null;
    //左右移動量の値
    [SerializeField] private int _axisMovePower = 1;
    //ジャンプしているか
    private bool _isFlayFlag = false;
    private bool _isJunpFlag = false;
    private float _Timer =0;
    private bool _isMoveKyeInput = false;
    private float _initialHeight = 0;
    [SerializeField]private NejikoDate _nejikoDate;
    private void Update()
    {
        if (!_nejikoDate.GetIsNejikoMove())
        {
            Debug.Log($"ねじ子の停止中");
            return;
        }
        float movePower = Time.deltaTime * _nejikoDate.GetNejikoSpeed();
        //ねじ子の位置を移動させる
        transform.Translate(0, 0, movePower);

        #region アニメーション
        if (movePower > 0)
        {
            _nejikoDate.GetNejikoAnimator().RunAnimation();
        }
        else
        {
            _nejikoDate.GetNejikoAnimator().RunStopAnimation();
        }
        if (!_isFlayFlag)
        {
            _nejikoDate.GetNejikoAnimator().JumpStopAnimation();
        }
        #endregion
        #region 入力処理
        if (_playerInput.InputMove.x == 0)
        {
            _isMoveKyeInput = false;
        }
        if (_playerInput.InputMove.x > 0 && !_isMoveKyeInput && transform.position.x < 1.5f)//inputMove.xが正の値　=　右キーの入力
        {
            transform.Translate(_axisMovePower, 0, 0);
            _isMoveKyeInput = true;
            Debug.Log($"右に移動:{_isMoveKyeInput}");
        }
        else if (_playerInput.InputMove.x < 0 && !_isMoveKyeInput && transform.position.x > -1.5f)//inputMove.xが不の値　=　左キーの入力
        {
            transform.Translate(-1 * _axisMovePower, 0, 0);
            _isMoveKyeInput = true;
            Debug.Log($"左に移動:{_isMoveKyeInput}");
        }
        #endregion
        #region ジャンプ処理
        if (_playerInput.IsJumpTrogger && !_isFlayFlag || _isJunpFlag)
        {
            _nejikoDate.GetNejikoAnimator().JumpAnimation();
            if (transform.position.y <= _nejikoDate.GetNejikoJumpHeight())
            {
                transform.position += Vector3.up / _nejikoDate.GetNejikoJumpSpeed() * _Timer;
                _isJunpFlag = true;
                _Timer += Time.deltaTime;
                return;
            }
            _isJunpFlag = false;
            Debug.Log($"ジャンプ:{_nejikoDate.GetNejikoJumpSpeed()}");
            _isFlayFlag = true;
            _Timer = 0;
        }
        else if (_isFlayFlag)
        {
            if (transform.position.y <= _initialHeight)
            {
                this.transform.position = new Vector3(transform.position.x, _initialHeight, transform.position.z);
                _isFlayFlag = false;
                return;
            }
            //transform.Translate(0,-Time.deltaTime * _gravity,0);
            transform.position -= Vector3.up / _nejikoDate.GetNejikoFallSpeed() * _Timer;
            _Timer += Time.deltaTime;
        }
        #endregion
    }
}