import { useEffect, useState } from "react";
import ContribuyentesTable from "../components/ContribuyentesTable";
import ComprobantesTable from "../components/ComprobantesTable";
import { fetchContribuyentes, fetchItbisTotal, fetchComprobantesByRnc } from "../api/contribuyentesApi";

export default function ContribuyentesPage(){
  const [all, setAll] = useState<any[]>([]);
  const [filtro, setFiltro] = useState("todos");
  const [loading, setLoading] = useState(true);

  const [selectedRnc, setSelectedRnc] = useState<string | null>(null);
  const [itbisTotal, setItbisTotal] = useState<string | null>(null);
  const [comprobantes, setComprobantes] = useState<any[]>([]);

  useEffect(() => {
    (async () => {
      const list = await fetchContribuyentes();
      setAll(list);
      setLoading(false);
    })();
  }, []);

  const data = filtro === "todos" ? all : all.filter(x => x.estatus.toLowerCase() === filtro);

  const handleSelect = async (rnc: string) => {
    setSelectedRnc(rnc);
    const [total, comps] = await Promise.all([
      fetchItbisTotal(rnc),
      fetchComprobantesByRnc(rnc)
    ]);
    setItbisTotal(total.itbisTotal);
    setComprobantes(comps);
  };

  if (loading) return <div className="min-h-screen flex items-center justify-center text-gray-600">Cargando…</div>;

  return (
    <div className="min-h-screen p-6 space-y-6">
      <div className="max-w-6xl mx-auto space-y-4">
        <div className="flex items-center justify-between">
          <h1 className="text-2xl font-bold text-indigo-800">Contribuyentes</h1>
          <div>
            <label className="mr-2 font-semibold">Filtrar por estatus:</label>
            <select value={filtro} onChange={e => setFiltro(e.target.value)} className="border rounded p-2">
              <option value="todos">Todos</option>
              <option value="activo">Activos</option>
              <option value="inactivo">Inactivos</option>
            </select>
          </div>
        </div>
        <ContribuyentesTable data={data} onSelect={handleSelect} />
      </div>

      {selectedRnc && (
        <div className="max-w-6xl mx-auto space-y-3">
          <div className="bg-white rounded-2xl shadow p-5">
            <h2 className="text-xl font-bold text-blue-700 mb-2">Detalle del contribuyente</h2>
            <p className="text-gray-700"><span className="font-semibold">RNC/Cédula:</span> {selectedRnc}</p>
            <p className="text-gray-700"><span className="font-semibold">Total ITBIS:</span> RD$ {itbisTotal}</p>
          </div>
          <div className="bg-white rounded-2xl shadow p-5">
            <h3 className="text-lg font-bold text-blue-700 mb-3">Comprobantes</h3>
            <ComprobantesTable data={comprobantes} />
          </div>
        </div>
      )}
    </div>
  );
}
