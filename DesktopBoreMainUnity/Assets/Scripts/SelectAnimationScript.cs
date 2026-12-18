using UnityEngine;

public class SelectAnimationScript : MonoBehaviour
{
    [SerializeField]
    private string animIdPropertyName;

    private Animator _animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = this.GetComponent<Animator>();
    }

    public void SelectAnimationById(int id)
    {
        _animator.SetInteger(animIdPropertyName, id);
    }
}
