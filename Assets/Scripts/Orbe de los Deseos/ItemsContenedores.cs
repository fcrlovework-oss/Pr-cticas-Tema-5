using ItemsOrbeDeseos;
using UnityEngine;

public class ItemsContenedores : ItemsInventario, IUsarItemOrbe
{
    #region Atributos Públicos:
    public int NumeroObjetosObtenibles {  get; set; }
    #endregion

    #region Atributos Privados:
    private ItemsInventario[] _itemsAlmacenados;
    #endregion

    #region Atributos Privados:
    //array de items en base a dificultad.
    #endregion

    #region Métodos Básicos:

    #endregion

    #region Métodos Públicos:
    public void Usar()
    {

    }
    #endregion
}
