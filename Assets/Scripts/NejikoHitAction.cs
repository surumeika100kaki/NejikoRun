using UnityEngine;
using System.Collections;

public class NejikoHitAction : MonoBehaviour
{
    [SerializeField] private NejikoDate _nejikoDate;
    [SerializeField] private LifeView _lifeView;

    //あたった相手のGameobjectを破棄する
    //非同期処理でネジ子を指定秒止まらせる
    private void OnTriggerEnter(Collider collider)
    {
        Debug.Log($"{collider.gameObject.name}に当たりました");
        Destroy(collider.gameObject);
        _nejikoDate.LifeDamager();
        _lifeView.LifeDamagerView(_nejikoDate.GetNejikoLife());
        _nejikoDate.NejikoMoveStateChange();
        StartCoroutine("NejikoStan");
        _nejikoDate.GetNejikoAnimator().RunStopAnimation();
        _nejikoDate.GetNejikoAnimator().DamageAnimation();
    }
    private IEnumerator NejikoStan()
    {
        yield return new WaitForSeconds(3.0f);
        _nejikoDate.NejikoMoveStateChange();
        _nejikoDate.GetNejikoAnimator().DamageStopAnimation();
    }
}
