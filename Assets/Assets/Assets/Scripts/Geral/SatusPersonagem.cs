using UnityEngine;

public class StatusPersonagem : MonoBehaviour
{
    public float _vidaMaxima = 100f;
    public float _vida = 100f;
    public float _velocidade = 5f;
    public float _defesa = 0f;
    public bool _iframe = false;

    private DropBau _dropBau;

    void Start()
    {
        _vida = _vidaMaxima;
        _dropBau = GetComponent<DropBau>();
    }

    public void ReceberDano(float _dano)
    {
        if (_iframe) return;

        float _danoFinal = Mathf.Max(_dano - _defesa, 0f);
        _vida = Mathf.Max(_vida - _danoFinal, 0f);

        if (_vida <= 0f)
        {
            Morrer();
        }
    }

    void Morrer()
    {
        if (CompareTag("Inimigo"))
        {
            GameObject _player = GameObject.FindGameObjectWithTag("Player");

            if (_player != null)
            {
                UltPlayer _ultPlayer = _player.GetComponent<UltPlayer>();
                SistemaNivel _sistemaNivel = _player.GetComponent<SistemaNivel>();

                if (_ultPlayer != null) _ultPlayer.RegistrarEliminacao();
                if (_sistemaNivel != null) _sistemaNivel.GanharXp();
            }

            if (_dropBau != null) _dropBau.TentarDropar();
        }

        Destroy(gameObject);
    }

    public void Curar(float _quantidade)
    {
        _vida = Mathf.Min(_vida + _quantidade, _vidaMaxima);
    }
}