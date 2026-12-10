using UnityEngine;

public class MovimentoPlayer : MonoBehaviour
{
    private Rigidbody2D _rb;
    private StatusPersonagem _status;
    private Movimentacao _movimentacao;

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
        float _x = 0f;
        float _y = 0f;

        if (Input.GetKey(KeyCode.W)) _y += 1f;
        if (Input.GetKey(KeyCode.S)) _y -= 1f;
        if (Input.GetKey(KeyCode.D)) _x += 1f;
        if (Input.GetKey(KeyCode.A)) _x -= 1f;

        Vector2 _direcao = new Vector2(_x, _y).normalized;

        _movimentacao.Mover(_direcao, _status._velocidade);
    }
}