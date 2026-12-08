using UnityEngine;

public class Jugador : MonoBehaviour
{
    #region Atributos Públicos:
    public int EnergiaJugador 
    {
        get
        {
            return _energiaJugador;
        }
        set
        {
            _energiaJugador = value;
            if(_energiaJugador < 0) _energiaJugador = 0;
            if(_energiaJugador > 100) _energiaJugador = 100;
        }
    }
    public int Monedas
    {
        get
        {
            return _monedasJugador;
        }
        set
        {
            _monedasJugador = value;
            if (_monedasJugador < 0) _monedasJugador = 0;
        }
    }

    #endregion

    #region Atributos Privados:
    private int _energiaJugador;
    private int _monedasJugador;
    #endregion

    #region Métodos Básicos:

    #endregion

    #region Métodos Personalizados:
    public void GestionandoEnergia(int energia)
    {
        _energiaJugador += energia; 
    }
    public void GestionandoMonedas(int monedas)
    {
        _monedasJugador += monedas; 
    }
    #endregion
}
