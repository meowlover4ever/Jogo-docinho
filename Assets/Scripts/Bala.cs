using UnityEngine;

public class Bala : MonoBehaviour
{
    public float _velocidade = 10f;
    public float _tempoDeVida = 3f;
    public float _dano = 10f;

    private Rigidbody2D _rb;
    private Vector2 _direcao;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f;
        Destroy(gameObject, _tempoDeVida);
    }

    public void Definir(Vector2 _novaDirecao)
    {
        _direcao = _novaDirecao.normalized;
        float _angulo = Mathf.Atan2(_direcao.y, _direcao.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, _angulo);
    }

    void FixedUpdate()
    {
        _rb.MovePosition(_rb.position + _direcao * _velocidade * Time.fixedDeltaTime);
    }

    void OnTriggerEnter2D(Collider2D _outro)
    {
        Atingir(_outro.gameObject);
    }

    void OnCollisionEnter2D(Collision2D _colisao)
    {
        Atingir(_colisao.gameObject);
    }

    void Atingir(GameObject _alvo)
    {
        if (_alvo.CompareTag("Player")) return;

        StatusPersonagem _statusAlvo = _alvo.GetComponent<StatusPersonagem>();

        if (_statusAlvo != null)
        {
            _statusAlvo.ReceberDano(_dano);
        }

        if (_alvo.CompareTag("Inimigo"))
        {
            Destroy(gameObject);
        }
    }
}