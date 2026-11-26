using UnityEngine;

public class NejikoHitAction : MonoBehaviour
{
    [SerializeField] private NejikoDate _nejikoDate;
    [SerializeField] private LifeView _lifeView;

    private void OnTriggerEnter(Collider collider)
    {
        Debug.Log($"{collider.gameObject.name}‚É“–‚½‚è‚Ü‚µ‚½");
        Destroy(collider.gameObject);
        _nejikoDate.LifeDamager();
        _lifeView.LifeDamagerView(_nejikoDate.GetNejikoLife());
    }
}
