/*
 * RN-S6-10. Lo que se ve en la ficha de quien no tiene plan pagado, en el lugar del calendario.
 *
 * Desde el 30-dic-2026 aparecer y ser contactado es gratis: la ficha va entera y con su contacto,
 * y lo unico que no hay es la agenda en linea (CU-12).
 *
 * El texto no dice que la persona "no paga": eso es entre ella y ZASS!, no algo que se le cuente
 * a un desconocido que escaneo su tarjeta.
 *
 * TEXTO PROPUESTO, pendiente de aprobacion de Pablo (CONTRIBUIR.md, "textos visibles").
 */
export function SinHorasPorAhora({ nombre }: { nombre: string }) {
  return (
    <section className="bloque agenda" aria-labelledby="agenda-titulo">
      <h2 id="agenda-titulo">Agendar una hora con {nombre.split(' ')[0]}</h2>
      <p className="bloque-texto bloque-vacio">
        {nombre.split(' ')[0]} no está tomando horas por ahora desde ZASS!. Para coordinar, usa
        los datos de contacto de su ficha.
      </p>
    </section>
  )
}
