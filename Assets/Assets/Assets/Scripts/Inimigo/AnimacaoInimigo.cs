using UnityEngine;

public class AnimacaoInimigo : MonoBehaviour
{
    public string _parametro = "isRunning";
    private Animator _animator;
    private Rigidbody2D _rb;
    public float _limiteMovimento = 0.1f;

    void Start()
    {
        _animator = GetComponent<Animator>();
        _animator.SetBool(_parametro, true);
        _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        bool _andando = _rb.linearVelocity.sqrMagnitude > _limiteMovimento * _limiteMovimento;
        _animator.SetBool(_parametro, _andando);
    }
}