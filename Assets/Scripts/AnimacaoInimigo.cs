using UnityEngine;

public class AnimacaoInimigo : MonoBehaviour
{
    public string _parametro = "isRunning";

    private Animator _animator;

    void Start()
    {
        _animator = GetComponent<Animator>();
        _animator.SetBool(_parametro, true);
    }
}