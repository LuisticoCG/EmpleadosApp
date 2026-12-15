function formatearFecha(iso) {
  const [anio, mes, dia] = iso.slice(0, 10).split('-');
  return `${dia}/${mes}/${anio}`;
}

export default function EmpleadosTabla({ empleados, onEditar, onEliminar }) {
  if (empleados.length === 0) {
    return <p className="vacio">Aún no hay empleados registrados.</p>;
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
            <td>{empleado.id}</td>
            <td>{empleado.nombre}</td>
            <td>{empleado.telefono}</td>
            <td>{empleado.puesto}</td>
            <td>{formatearFecha(empleado.fechaIngreso)}</td>
            <td>
              <div className="acciones">
                <button onClick={() => onEditar(empleado)}>Editar</button>
                <button className="peligro" onClick={() => onEliminar(empleado)}>
                  Eliminar
                </button>
              </div>
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}
