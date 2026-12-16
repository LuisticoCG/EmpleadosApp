function formatearFecha(iso) {
  const [anio, mes, dia] = iso.slice(0, 10).split('-');
  return `${dia}/${mes}/${anio}`;
}

export default function EmpleadosTabla({ empleados, hayBusqueda, onEditar, onEliminar }) {
  if (empleados.length === 0) {
    return (
      <p className="vacio">
        {hayBusqueda ? 'Ningún empleado coincide con la búsqueda.' : 'Aún no hay empleados registrados.'}
      </p>
    );
  }

  return (
    <table>
      <thead>
        <tr>
          <th>Id</th>
          <th>Nombre</th>
          <th>Teléfono</th>
          <th>Puesto</th>
          <th>Ingreso</th>
          <th>Acciones</th>
        </tr>
      </thead>
      <tbody>
        {empleados.map((empleado) => (
          <tr key={empleado.id}>
            <td className="id">{empleado.id}</td>
            <td className="nombre">{empleado.nombre}</td>
            <td>{empleado.telefono}</td>
            <td><span className="etiqueta">{empleado.puesto}</span></td>
            <td>{formatearFecha(empleado.fechaIngreso)}</td>
            <td>
              <div className="acciones">
                <button className="secundario" onClick={() => onEditar(empleado)}>Editar</button>
                <button className="peligro" onClick={() => onEliminar(empleado)}>Eliminar</button>
              </div>
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}
