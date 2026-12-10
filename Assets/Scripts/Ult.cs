using System.Collections;
using UnityEngine;

public class UltPlayer : MonoBehaviour
{
    public int _nivelParaLiberar = 50;
    public int _eliminacoesNecessarias = 50;
    public float _duracao = 8f;
    public float _multiplicadorVelocidade = 1.5f;
    public string _parametroTransformado = "Transformado";

    public int _eliminacoes = 0;
    public bool _ultLiberada = false;

    private StatusPersonagem _status;
    private SistemaNivel _sistemaNivel;
    private Animator _animator;
    private bool _ultAtiva = false;

    void Start()
    {
        _status = GetComponent<StatusPersonagem>();
        _sistemaNivel = GetComponent<SistemaNivel>();
        _animator = GetComponent<Animator>();

        if (_animator == null) Debug.LogError("UltPlayer: o Player não tem Animator.");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) && _ultLiberada && !_ultAtiva)
        {
            StartCoroutine(AtivarUlt());
        }
    }

    public void RegistrarEliminacao()
    {
        if (_sistemaNivel._nivel < _nivelParaLiberar) return;
        if (_ultLiberada || _ultAtiva) return;

        _eliminacoes++;

        if (_eliminacoes >= _eliminacoesNecessarias)
        {
            _ultLiberada = true;
        }
    }

    IEnumerator AtivarUlt()
    {
        _ultAtiva = true;
        _ultLiberada = false;
        _eliminacoes = 0;

        float _velocidadeOriginal = _status._velocidade;

        if (_animator != null) _animator.SetBool(_parametroTransformado, true);
        _status._velocidade = _velocidadeOriginal * _multiplicadorVelocidade;
        _status._iframe = true;

        yield return new WaitForSeconds(_duracao);

        if (_animator != null) _animator.SetBool(_parametroTransformado, false);
        _status._velocidade = _velocidadeOriginal;
        _status._iframe = false;
        _ultAtiva = false;
    }
}
