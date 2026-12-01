using ItemsOrbeDeseos;
using UnityEngine;

public class EventSystemOrbe : MonoBehaviour
{
	#region Campos Privados:
	[SerializeField] private UIControlerOrbe _uiOrbe;
    [SerializeField] private CopiasItems _copiandoItems;

    #endregion

    #region Métodos Básicos:
    private void Start()
    {
        CopiandoItemsLucesEInicializando();
        SubscripcionesAEventos();
    }
    #endregion

    #region Métodos Privados:
    private void CopiandoItemsLucesEInicializando()
    {
        _copiandoItems.CopiandoItemsLuces(_copiandoItems._lucesPartida);
        _uiOrbe.BotonesIngredientes(_copiandoItems._lucesPartida);
    }
    private void SubscripcionesAEventos()
	{
		_uiOrbe.AñadesIngredienteALaOrbe += (luz) => AñadesIngredienteOrbe(luz);
    }

    private void AñadesIngredienteOrbe(ItemLuces luz)
	{
        luz.Cantidad -= 1;
        _uiOrbe.AñadoIngredienteALaOrbe(luz);
	}

	#endregion
}
