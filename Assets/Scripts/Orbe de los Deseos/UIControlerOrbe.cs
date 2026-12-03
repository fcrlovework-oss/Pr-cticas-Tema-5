using ItemsOrbeDeseos;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIControlerOrbe : MonoBehaviour
{
    #region Propiedades:
    public event Action <ItemLuces, BotonIngrediente, BotonIngredientesMezcla[]> AñadesIngredienteALaOrbe;
    //public event Action <BotonIngredientesMezcla, BotonIngrediente> DevuelvesIngredienteMezcla;
    public event Action <BotonIngredientesMezcla, BotonIngredientesMezcla, BotonMezclar> AlPulsarbotonMezcla;

    #endregion

    #region Atributos Privados:
    [Header("Ingredientes Orbe")]
    [SerializeField]private BotonIngrediente _prefabBotonIngrediente;
    [SerializeField]private Transform _panelIngredientes;
    [SerializeField]private BotonIngredientesMezcla [] _ingredienteMezcla = new BotonIngredientesMezcla[2];

    [Header("Boton de Mezcla")]
    [SerializeField]private BotonMezclar _mezclamosIngredientes;

    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        _mezclamosIngredientes.AlMezclar += () => AlPulsarbotonMezcla?.Invoke(_ingredienteMezcla[0], _ingredienteMezcla[1], _mezclamosIngredientes);
    }
    #endregion

    #region Métodos Públicos:
    public void BotonesIngredientes(ItemLuces[] arrayLuces)
    {
        for (int i = 0; i < arrayLuces.Length; i++)
        {
            BotonIngrediente botonIngrediente = Instantiate(_prefabBotonIngrediente, _panelIngredientes);
            botonIngrediente.ItemLuz = arrayLuces[i];
            botonIngrediente.ItemLuz.Cantidad = 5;
            botonIngrediente.AlpulsarIngrediente += (luz, botonLuz) => AñadesIngredienteALaOrbe?.Invoke(luz, botonLuz, _ingredienteMezcla);
            
        }
    }

    //public void AñadoIngredienteALaOrbe(ItemLuces luz, BotonIngrediente botonIngredienteItem)
    //{
    //    for (int i = 0; i < _ingredienteMezcla.Length; i++)
    //    {
    //        if (_ingredienteMezcla[i].ItemIngrediente == null)
    //        {
    //            if(luz.Cantidad > 0)
    //            { 
    //                _ingredienteMezcla[i].ItemIngrediente = luz;
    //                _ingredienteMezcla[i].VincularPanelIngrente(botonIngredienteItem);
    //                _ingredienteMezcla[i].AlpulsarIngredienteMezcla += (ItemMezcla, botonIngredienteItem) => DevuelvesIngredienteMezcla?.Invoke(ItemMezcla, botonIngredienteItem);
    //                luz.Cantidad -= 1;
    //                botonIngredienteItem.ActualizarCantidad();
    //                break;
    //            }
    //        }
    //    }
    //}

    //public void DevuelvoIngrediente(BotonIngredientesMezcla ItemMezcla, BotonIngrediente botonIngredienteItem)
    //{
    //    if(ItemMezcla.ItemIngrediente != null)
    //    {
    //        ItemMezcla.ItemIngrediente = null;
    //        botonIngredienteItem.ItemLuz.Cantidad += 1;
    //        botonIngredienteItem.ActualizarCantidad();
    //    }
        

    //}

    #endregion
}
