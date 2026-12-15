const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5085/api';

async function manejarRespuesta(respuesta) {
  if (respuesta.ok) {
    return respuesta.status === 204 ? null : respuesta.json();
  }

  let mensaje = `Error ${respuesta.status}`;
  let errores = null;
  try {
    const problema = await respuesta.json();
    mensaje = problema.detail ?? problema.title ?? mensaje;
    errores = problema.errors ?? null;
  } catch {
    // La respuesta no traía JSON
  }

  const error = new Error(mensaje);
  error.errores = errores;
  throw error;
}

export async function obtenerEmpleados() {
  return manejarRespuesta(await fetch(`${API_URL}/empleados`));
}

export async function crearEmpleado(empleado) {
  return manejarRespuesta(await fetch(`${API_URL}/empleados`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(empleado),
  }));
}

export async function actualizarEmpleado(id, empleado) {
  return manejarRespuesta(await fetch(`${API_URL}/empleados/${id}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(empleado),
  }));
}

export async function eliminarEmpleado(id) {
  return manejarRespuesta(await fetch(`${API_URL}/empleados/${id}`, {
    method: 'DELETE',
  }));
}
