import type { ContribuyenteDto } from "../api/contribuyentesApi";

export default function ContribuyentesTable({
  data, onSelect
}: { data: ContribuyenteDto[]; onSelect: (rnc: string)=>void }){
  return (
    <div className="overflow-x-auto rounded-2xl shadow bg-white">
      <table className="min-w-full border-collapse">
        <thead className="bg-indigo-600 text-white">
          <tr>
            <th className="p-3 text-left">RNC/Cédula</th>
            <th className="p-3 text-left">Nombre</th>
            <th className="p-3 text-left">Tipo</th>
            <th className="p-3 text-left">Estatus</th>
            <th className="p-3 text-left">Acciones</th>
          </tr>
        </thead>
        <tbody>
          {data.map(c => (
            <tr key={c.rncCedula} className="border-b hover:bg-gray-50">
              <td className="p-3">{c.rncCedula}</td>
              <td className="p-3">{c.nombre}</td>
              <td className="p-3">{c.tipo}</td>
              <td className="p-3">
                {c.estatus.toLowerCase() === "activo" ? (
                  <span className="px-3 py-1 text-sm font-semibold text-green-700 bg-green-100 rounded-full">
                    Activo
                  </span>
                ) : (
                  <span className="px-3 py-1 text-sm font-semibold text-red-700 bg-red-100 rounded-full">
                    Inactivo
                  </span>
                )}
              </td>
              <td className="p-3">
                <button onClick={() => onSelect(c.rncCedula)}
                  className="px-3 py-1 text-sm bg-indigo-600 text-white rounded-xl hover:bg-indigo-700 transition">
                  Ver comprobantes
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
