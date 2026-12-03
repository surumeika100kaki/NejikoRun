using UnityEngine;

public class NejikoAnimator : MonoBehaviour
{
    private Animator _nejikoAnimator;
    void Start()
    {
        _nejikoAnimator = GetComponent<Animator>();
    }
    public void RunAnimation()
    {
        _nejikoAnimator.SetBool("run", true);
    }
    public void RunStopAnimation()
    {
        _nejikoAnimator.SetBool("run", false);
    }
    public void JumpAnimation()
    {
        _nejikoAnimator.SetBool("jump", true);
    }
    public void JumpStopAnimation()
    {
        _nejikoAnimator.SetBool("jump", false);
    }
    public void DamageAnimation()
    {
        _nejikoAnimator.SetBool("damage", true);
    }
    public void DamageStopAnimation()
    {
        _nejikoAnimator.SetBool("damage", false);
    }
}
