using UnityEngine;
using UnityEngine.UI;

public class LifeView : MonoBehaviour
{
    [SerializeField] private Image[] _lifeImages;
    public void LifeDamagerView(int _nejikoLife)
    {
        _lifeImages[_nejikoLife].enabled = false;
    }
    void Update()
    {
    }
}
