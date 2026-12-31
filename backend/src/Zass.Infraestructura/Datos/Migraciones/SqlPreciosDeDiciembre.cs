namespace Zass.Infraestructura.Datos.Migraciones;

/// <summary>
/// El SQL de la migracion PreciosDeDiciembre, aparte para que las pruebas de integracion ejecuten
/// EXACTAMENTE este texto (SuscripcionesIntegracionPruebas).
///
/// <para>NO EDITAR una vez fusionada: es parte de una migracion. Un cambio va en otra nueva.</para>
/// </summary>
internal static class SqlPreciosDeDiciembre
{
    /// <summary>
    /// El Esencial (2) queda inactivo y el cobro automatico no renueva un plan inactivo. Quien lo
    /// tuviera pasa al Profesional (4), que trae mas y ahora cuesta menos que lo que pagaba.
    /// </summary>
    internal const string PasarEsencialAProfesional =
        "UPDATE suscripciones SET plan_id = 4 WHERE plan_id = 2;";

    /// <summary>
    /// Los fundadores (3) en su mes gratis llegan al 8-abr-2027 inclusive, hora de Chile. La
    /// condicion sobre vigente_hasta es la que impide quitarle dias a quien ya tenia mas.
    /// </summary>
    internal const string ExtenderFundadores =
        """
        UPDATE suscripciones SET vigente_hasta = '2027-04-09T03:59:59Z'
         WHERE plan_id = 3 AND estado = 'Prueba' AND vigente_hasta < '2027-04-09T03:59:59Z';
        """;
}
