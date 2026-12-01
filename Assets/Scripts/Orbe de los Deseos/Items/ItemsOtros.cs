using ItemsOrbeDeseos;
using UnityEngine;

public class ItemsOtros : ItemsInventario, IUsarItemOrbe
{
    #region Atributos Públicos:
    public bool Usable { get; set; }
    public bool HaceDaño { get; set; }
    public bool DaVida { get; set; }
    public int Energia { get; set; }
    public int Daño { get; set; }
    #endregion

    #region Atributos Privados:

    #endregion

    #region Métodos Básicos:

    #endregion

    #region Métodos Públicos:
    public void Usar()
    {
        if(Usable)
        {

        }
    }
    #endregion
}
