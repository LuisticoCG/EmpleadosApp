import { useEffect, useState } from 'react';
import {
  obtenerEmpleados,
  crearEmpleado,
  actualizarEmpleado,
  eliminarEmpleado,
} from './api/empleadosApi';
import EmpleadoForm from './components/EmpleadoForm';
import EmpleadosTabla from './components/EmpleadosTabla';
import './App.css';

function describirError(error) {
  if (error.errores) return Object.values(error.errores).flat().join(' ');
  if (error instanceof TypeError) return 'No se pudo conectar con la API. ¿Está corriendo?';
  return error.message;
}

export default function App() {
  const [empleados, setEmpleados] = useState([]);
  const [editando, setEditando] = useState(null);
  const [cargando, setCargando] = useState(true);
  const [guardando, setGuardando] = useState(false);
  const [error, setError] = useState(null);
  const [mensaje, setMensaje] = useState(null);

  useEffect(() => {
    obtenerEmpleados()
      .then(setEmpleados)
      .catch((e) => setError(describirError(e)))
      .finally(() => setCargando(false));
  }, []);

  async function recargar() {
    setEmpleados(await obtenerEmpleados());
  }

  async function guardar(datos) {
    setGuardando(true);
    setError(null);
    try {
      if (editando) {
        await actualizarEmpleado(editando.id, datos);
        setMensaje('Empleado actualizado.');
        setEditando(null);
      } else {
        await crearEmpleado(datos);
        setMensaje('Empleado agregado.');
      }
      await recargar();
      return true;
    } catch (e) {
      setError(describirError(e));
      return false;
    } finally {
      setGuardando(false);
    }
  }

  async function eliminar(empleado) {
    const confirmado = window.confirm(
      `¿Eliminar a ${empleado.nombre}? Esta acción no se puede deshacer.`
    );
    if (!confirmado) return;

    setError(null);
    try {
      await eliminarEmpleado(empleado.id);
      if (editando?.id === empleado.id) setEditando(null);
      setMensaje('Empleado eliminado.');
      await recargar();
    } catch (e) {
      setError(describirError(e));
    }
  }

  function empezarEdicion(empleado) {
    setEditando(empleado);
    setMensaje(null);
    setError(null);
  }

  return (
    <main className="contenedor">
      <header>
        <h1>Gestión de empleados</h1>
        <p>CRUD con ASP.NET Core, SQL Server y React</p>
      </header>

      {error && <div className="alerta error">{error}</div>}
      {mensaje && !error && <div className="alerta exito">{mensaje}</div>}

      <section className="grid">
        <EmpleadoForm
          key={editando?.id ?? 'nuevo'}
          empleado={editando}
          onGuardar={guardar}
          onCancelar={() => setEditando(null)}
          guardando={guardando}
        />
        <div className="tabla">
          {cargando ? (
            <p>Cargando...</p>
          ) : (
            <EmpleadosTabla
              empleados={empleados}
              onEditar={empezarEdicion}
              onEliminar={eliminar}
            />
          )}
        </div>
      </section>
    </main>
  );
}
