import type { ComprobanteDto } from "../api/contribuyentesApi";

export default function ComprobantesTable({ data }:{ data: ComprobanteDto[] }){
  return (
    <div className="overflow-x-auto rounded-2xl shadow bg-white">
      <table className="min-w-full border-collapse">
        <thead className="bg-blue-500 text-white">
          <tr>
            <th className="p-3 text-left">NCF</th>
            <th className="p-3 text-left">Monto</th>
            <th className="p-3 text-left">ITBIS</th>
          </tr>
        </thead>
        <tbody>
          {data.map((c, idx) => (
            <tr key={idx} className="border-b hover:bg-gray-50">
              <td className="p-3">{c.ncf}</td>
              <td className="p-3">{c.monto}</td>
              <td className="p-3">{c.itbis18}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
