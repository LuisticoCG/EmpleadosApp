export default function Buscador({ valor, onCambiar }) {
  return (
    <div className="buscador">
      <input
        type="search"
        placeholder="Buscar por nombre o puesto..."
        value={valor}
        onChange={(e) => onCambiar(e.target.value)}
        aria-label="Buscar empleados"
      />
    </div>
  );
}
