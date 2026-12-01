using ItemsOrbeDeseos;
using System;
using UnityEngine;
using UnityEngine.UI;

public class UIControlerOrbe : MonoBehaviour
{
    #region Propiedades:
    public event Action <ItemLuces> AñadesIngredienteALaOrbe;
    
    #endregion

    #region Atributos Privados:
    [Header("Ingredientes Orbe")]
    [SerializeField]private BotonIngrediente _prefabBotonIngrediente;
    [SerializeField]private Transform _panelIngredientes;
    [SerializeField]private BotonIngredientesMezcla [] _ingredienteMezcla = new BotonIngredientesMezcla[2];

    #endregion

    #region Métodos Básicos:
    private void Start()
    {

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
            botonIngrediente.AlpulsarIngrediente += (luz) => AñadesIngredienteALaOrbe?.Invoke(luz);
        }
    }

    public void AñadoIngredienteALaOrbe(ItemLuces luz)
    {
        for (int i = 0; i < _ingredienteMezcla.Length; i++)
        {
            if (_ingredienteMezcla[i].ItemIngrediente == null)
            {
                _ingredienteMezcla[i].ItemIngrediente = luz;
                break;
            }
        }
    }

    #endregion
}
