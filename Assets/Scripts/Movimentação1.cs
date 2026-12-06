using UnityEngine;

public class Movimentacao
{
    private Rigidbody2D _rb;

    public Movimentacao(Rigidbody2D _rigidbody)
    {
        _rb = _rigidbody;
    }

    public void Mover(Vector2 _direcao, float _velocidade)
    {
        _rb.linearVelocity = _direcao * _velocidade;
    }
}