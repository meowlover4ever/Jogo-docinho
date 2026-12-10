using UnityEngine;

public class SistemaNivel : MonoBehaviour
{
    public int _nivel = 1;
    public float _xp = 0f;
    public float _xpInicial = 30f;
    public float _xpPorInimigo = 6f;
    public float _multiplicadorPorNivel = 1.1f;

    public float _xpNecessario;
    public int _totalEliminacoes = 0;

    void Start()
    {
        _xpNecessario = Mathf.Ceil(_xpInicial);
    }

    public void GanharXp()
    {
        _totalEliminacoes++;
        _xp += _xpPorInimigo;

        if (_xp >= _xpNecessario)
        {
            SubirNivel();
        }
    }

    void SubirNivel()
    {
        _nivel++;
        _xp = 0f;
        float _novoXp = Mathf.Round(_xpNecessario * _multiplicadorPorNivel * 100f) / 100f;
        _xpNecessario = Mathf.Ceil(_novoXp);
    }
}