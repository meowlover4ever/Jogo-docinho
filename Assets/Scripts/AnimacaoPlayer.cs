using UnityEngine;

public class AnimacaoPlayer : MonoBehaviour
{
    public string _parametroAndando = "Andando";
    public float _limiteMovimento = 0.1f;
    public bool _depurar = false;

    private Animator _animator;
    private Rigidbody2D _rb;
    private string _ultimoClipe = "";

    void Start()
    {
        _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (_animator == null || _rb == null) return;

        bool _andando = _rb.velocity.sqrMagnitude > _limiteMovimento * _limiteMovimento;
        _animator.SetBool(_parametroAndando, _andando);

        if (_depurar) MostrarClipe();
    }

    void MostrarClipe()
    {
        AnimatorClipInfo[] _clipes = _animator.GetCurrentAnimatorClipInfo(0);
        string _nome = _clipes.Length > 0 ? _clipes[0].clip.name : "NENHUM (estado sem clip)";

        if (_nome == _ultimoClipe) return;

        _ultimoClipe = _nome;
        Debug.Log("Clip tocando: " + _nome);
    }
}