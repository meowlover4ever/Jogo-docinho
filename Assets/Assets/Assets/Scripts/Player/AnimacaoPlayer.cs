using UnityEngine;

public class AnimacaoPlayer : MonoBehaviour
{
    public string _parametroAndando = "Andando";
    public float _limiteMovimento = 0.1f;

    private Animator _animator;
    private Rigidbody2D _rb;

    void Start()
    {
        _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        bool _andando = _rb.linearVelocity.sqrMagnitude > _limiteMovimento * _limiteMovimento;
        _animator.SetBool(_parametroAndando, _andando);
    }
}