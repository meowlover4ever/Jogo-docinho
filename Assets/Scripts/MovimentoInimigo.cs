using UnityEngine;

public class MovimentoInimigo : MonoBehaviour
{
    public float _intervaloBusca = 0.25f;

    private Rigidbody2D _rb;
    private StatusPersonagem _status;
    private Movimentacao _movimentacao;
    private Transform _alvo;
    private float _proximaBusca = 0f;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _status = GetComponent<StatusPersonagem>();
        _rb.gravityScale = 0f;
        _rb.freezeRotation = true;
        _movimentacao = new Movimentacao(_rb);
    }

    void Update()
    {
        if (Time.time >= _proximaBusca)
        {
            _alvo = BuscarPlayerMaisProximo();
            _proximaBusca = Time.time + _intervaloBusca;
        }

        if (_alvo == null)
        {
            _movimentacao.Mover(Vector2.zero, 0f);
            return;
        }

        Vector2 _direcao = ((Vector2)_alvo.position - _rb.position).normalized;
        _movimentacao.Mover(_direcao, _status._velocidade);
    }

    Transform BuscarPlayerMaisProximo()
    {
        GameObject[] _players = GameObject.FindGameObjectsWithTag("Player");
        Transform _maisProximo = null;
        float _menorDistancia = Mathf.Infinity;

        foreach (GameObject _player in _players)
        {
            float _distancia = Vector2.Distance(_rb.position, _player.transform.position);

            if (_distancia < _menorDistancia)
            {
                _menorDistancia = _distancia;
                _maisProximo = _player.transform;
            }
        }

        return _maisProximo;
    }
}