import axios from "axios";
const api = axios.create({ baseURL: "https://localhost:7159/api" });

export interface ContribuyenteDto {
  rncCedula: string; nombre: string; tipo: string; estatus: string;
}
export interface ComprobanteDto {
  rncCedula: string; ncf: string; monto: string; itbis18: string;
}

export async function fetchContribuyentes(): Promise<ContribuyenteDto[]> {
  const { data } = await api.get("/contribuyentes");
  return data;
}

export async function fetchItbisTotal(rnc: string): Promise<{ rncCedula: string; itbisTotal: string; }> {
  const { data } = await api.get(`/contribuyentes/${rnc}/itbis-total`);
  return data;
}

export async function fetchComprobantesByRnc(rnc: string): Promise<ComprobanteDto[]> {
  const { data } = await api.get<ComprobanteDto[]>("/comprobantes");
  return data.filter(x => x.rncCedula === rnc);
}
