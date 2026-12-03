using ItemsOrbeDeseos;
using System;
using UnityEngine;
using UnityEngine.UI;

public class BotonMezclar : MonoBehaviour
{
	#region Propiedades:
	public event Action AlMezclar;
    #endregion

    #region Campos:
    [SerializeField] private ItemLuces[] _lucesMezcla = new ItemLuces[2];
    [SerializeField] private ItemsInventario[] _ItemsTotales;
    private Button _botonMezclar;
    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        _botonMezclar = GetComponent<Button>();
        _botonMezclar.onClick.AddListener(() => AlMezclar?.Invoke());
    }
    #endregion

    #region Métodos Privados:

    #endregion

    #region Métodos Públicos:
    //public void TomamosIngredientes(ItemLuces[] _ItemsIngredientes)
    //{
    //    _lucesMezcla = _ItemsIngredientes;

    //}

    //public void TomamosItemsTotales(ItemsInventario[] _ItemsInventario)
    //{
    //    _ItemsTotales = new ItemsInventario[_ItemsInventario.Length];
    //    _ItemsTotales = _ItemsInventario;

    //}
    #endregion
}
