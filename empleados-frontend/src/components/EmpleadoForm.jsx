import { useState } from 'react';

const VACIO = { nombre: '', telefono: '', puesto: '', fechaIngreso: '' };

function aFormulario(empleado) {
  if (!empleado) return VACIO;
  return {
    nombre: empleado.nombre,
    telefono: empleado.telefono,
    puesto: empleado.puesto,
    fechaIngreso: empleado.fechaIngreso.slice(0, 10),
  };
}

export default function EmpleadoForm({ empleado, onGuardar, onCancelar, guardando }) {
  const [datos, setDatos] = useState(() => aFormulario(empleado));
  const editando = Boolean(empleado);

  function cambiar(e) {
    setDatos({ ...datos, [e.target.name]: e.target.value });
  }

  async function enviar(e) {
    e.preventDefault();
    const ok = await onGuardar(datos);
    if (ok && !editando) setDatos(VACIO);
  }

  return (
    <form className="formulario" onSubmit={enviar}>
      <h2>{editando ? 'Editar empleado' : 'Nuevo empleado'}</h2>

      <label>
        Nombre
        <input name="nombre" value={datos.nombre} onChange={cambiar} required maxLength={100} />
      </label>

      <label>
        Teléfono
        <input
          name="telefono"
          value={datos.telefono}
          onChange={cambiar}
          required
          pattern="\d{10}"
          title="Debe tener 10 dígitos"
          inputMode="numeric"
        />
      </label>

      <label>
        Puesto
        <input name="puesto" value={datos.puesto} onChange={cambiar} required maxLength={100} />
      </label>

      <label>
        Fecha de ingreso
        <input type="date" name="fechaIngreso" value={datos.fechaIngreso} onChange={cambiar} required />
      </label>

      <div className="acciones">
        <button type="submit" disabled={guardando}>
          {guardando ? 'Guardando...' : editando ? 'Guardar cambios' : 'Agregar'}
        </button>
        {editando && (
          <button type="button" className="secundario" onClick={onCancelar}>
            Cancelar
          </button>
        )}
      </div>
    </form>
  );
}
