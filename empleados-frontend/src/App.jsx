import { useEffect, useMemo, useState } from 'react';
import {
  obtenerEmpleados,
  crearEmpleado,
  actualizarEmpleado,
  eliminarEmpleado,
} from './api/empleadosApi';
import EmpleadoForm from './components/EmpleadoForm';
import EmpleadosTabla from './components/EmpleadosTabla';
import Buscador from './components/Buscador';
import './App.css';

function describirError(error) {
  if (error.errores) return Object.values(error.errores).flat().join(' ');
  if (error instanceof TypeError) return 'No se pudo conectar con la API. ¿Está corriendo?';
  return error.message;
}

function normalizar(texto) {
  return texto.normalize('NFD').replace(/[̀-ͯ]/g, '').toLowerCase();
}

export default function App() {
  const [empleados, setEmpleados] = useState([]);
  const [editando, setEditando] = useState(null);
  const [cargando, setCargando] = useState(true);
  const [guardando, setGuardando] = useState(false);
  const [error, setError] = useState(null);
  const [mensaje, setMensaje] = useState(null);
  const [busqueda, setBusqueda] = useState('');

  useEffect(() => {
    obtenerEmpleados()
      .then(setEmpleados)
      .catch((e) => setError(describirError(e)))
      .finally(() => setCargando(false));
  }, []);

  // El mensaje de éxito se oculta solo después de 3 segundos
  useEffect(() => {
    if (!mensaje) return;
    const temporizador = setTimeout(() => setMensaje(null), 3000);
    return () => clearTimeout(temporizador);
  }, [mensaje]);

  // Filtra en el navegador por nombre o puesto, sin importar acentos ni mayúsculas
  const empleadosFiltrados = useMemo(() => {
    const termino = normalizar(busqueda.trim());
    if (!termino) return empleados;
    return empleados.filter(
      (e) => normalizar(e.nombre).includes(termino) || normalizar(e.puesto).includes(termino)
    );
  }, [empleados, busqueda]);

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
    <div className="pagina">
      <header className="encabezado">
        <div className="encabezado-contenido">
          <div>
            <h1>Gestión de empleados</h1>
            <p>ASP.NET Core · SQL Server · React</p>
          </div>
          <div className="contador">
            <span className="contador-numero">{empleados.length}</span>
            <span className="contador-texto">
              {empleados.length === 1 ? 'empleado' : 'empleados'}
            </span>
          </div>
        </div>
      </header>

      <main className="contenedor">
        {error && (
          <div className="alerta error" role="alert">
            <span>{error}</span>
            <button className="cerrar" onClick={() => setError(null)} aria-label="Cerrar">×</button>
          </div>
        )}
        {mensaje && !error && <div className="alerta exito" role="status">✓ {mensaje}</div>}

        <section className="grid">
          <div className="tarjeta">
            <EmpleadoForm
              key={editando?.id ?? 'nuevo'}
              empleado={editando}
              onGuardar={guardar}
              onCancelar={() => setEditando(null)}
              guardando={guardando}
            />
          </div>

          <div className="tarjeta">
            <div className="tarjeta-encabezado">
              <h2>Empleados registrados</h2>
              <Buscador valor={busqueda} onCambiar={setBusqueda} />
            </div>
            <div className="tabla">
              {cargando ? (
                <p className="vacio">Cargando...</p>
              ) : (
                <EmpleadosTabla
                  empleados={empleadosFiltrados}
                  hayBusqueda={busqueda.trim() !== ''}
                  onEditar={empezarEdicion}
                  onEliminar={eliminar}
                />
              )}
            </div>
            {!cargando && busqueda.trim() !== '' && (
              <p className="resultado-busqueda">
                Mostrando {empleadosFiltrados.length} de {empleados.length}
              </p>
            )}
          </div>
        </section>
      </main>
    </div>
  );
}
