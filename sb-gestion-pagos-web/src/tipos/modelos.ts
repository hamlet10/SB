/**
 * Contratos de datos compartidos con la API.
 * Reflejan uno a uno los objetos de transferencia expuestos por el backend.
 */

export type EstadoEmpleado = 'Activo' | 'Inactivo';

export type RolUsuario = 'Administrador' | 'Usuario';

export type ClaseCampo = 'Moneda' | 'Cantidad' | 'Porcentaje';

export interface CampoTipoEmpleado {
  clave: string;
  etiqueta: string;
  clase: ClaseCampo;
  valorMinimo: number;
  valorMaximo: number | null;
  ayuda: string;
}

export interface DefinicionTipoEmpleado {
  claveTipo: string;
  nombre: string;
  descripcionFormula: string;
  campos: CampoTipoEmpleado[];
}

export interface ConceptoPago {
  descripcion: string;
  formula: string;
  monto: number;
}

export interface Empleado {
  id: number;
  claveTipo: string;
  nombreTipo: string;
  primerNombre: string;
  apellidoPaterno: string;
  nombreCompleto: string;
  numeroSeguroSocial: string;
  departamento: string;
  estado: EstadoEmpleado;
  valoresEspecificos: Record<string, number>;
  pagoSemanal: number;
  conceptosPago: ConceptoPago[];
  fechaCreacion: string;
  fechaActualizacion: string;
}

export interface SolicitudEmpleado {
  claveTipo: string;
  primerNombre: string;
  apellidoPaterno: string;
  numeroSeguroSocial: string;
  departamento: string;
  estado: EstadoEmpleado;
  valoresEspecificos: Record<string, number>;
}

export interface FiltroEmpleados {
  nombre?: string;
  departamento?: string;
  estado?: EstadoEmpleado | '';
  claveTipo?: string;
  numeroPagina?: number;
  tamanoPagina?: number;
}

export interface ResultadoPaginado<TElemento> {
  elementos: TElemento[];
  totalRegistros: number;
  numeroPagina: number;
  tamanoPagina: number;
  totalPaginas: number;
}

export interface Usuario {
  id: number;
  nombreUsuario: string;
  nombreCompleto: string;
  correoElectronico: string;
  rol: RolUsuario;
  estaActivo: boolean;
  fechaCreacion: string;
  fechaUltimoAcceso: string | null;
}

export interface SolicitudUsuario {
  nombreUsuario: string;
  nombreCompleto: string;
  correoElectronico: string;
  contrasena?: string;
  rol: RolUsuario;
  estaActivo: boolean;
}

export interface RespuestaInicioSesion {
  token: string;
  fechaExpiracion: string;
  usuario: Usuario;
}

export interface LineaReporteSemanal {
  identificadorEmpleado: number;
  nombreCompleto: string;
  numeroSeguroSocial: string;
  departamento: string;
  claveTipo: string;
  nombreTipo: string;
  conceptosPago: ConceptoPago[];
  pagoSemanal: number;
}

export interface ResumenTipoEmpleado {
  claveTipo: string;
  nombreTipo: string;
  cantidadEmpleados: number;
  totalPagado: number;
}

export interface ReporteSemanal {
  fechaInicioSemana: string;
  fechaFinSemana: string;
  fechaGeneracion: string;
  cantidadEmpleados: number;
  totalGeneral: number;
  resumenPorTipo: ResumenTipoEmpleado[];
  lineas: LineaReporteSemanal[];
}

export interface FiltroReporteSemanal {
  fechaReferencia?: string;
  departamento?: string;
  estado?: EstadoEmpleado | '';
  claveTipo?: string;
}

export interface EntidadGubernamental {
  id: number;
  nombre: string;
  categoria: string;
  poderDelEstado: string;
  sector: string;
}

export interface SolicitudEntidadGubernamental {
  nombre: string;
  categoria: string;
  poderDelEstado: string;
  sector: string;
}

export interface FiltroEntidadesGubernamentales {
  nombre?: string;
  categoria?: string;
  poderDelEstado?: string;
  sector?: string;
  numeroPagina?: number;
  tamanoPagina?: number;
}

export interface CatalogosEntidades {
  categorias: string[];
  poderesDelEstado: string[];
  sectores: string[];
}

/** Formato uniforme de error devuelto por la API. */
export interface RespuestaError {
  codigoEstado: number;
  mensaje: string;
  identificadorCorrelacion: string;
  errores?: Record<string, string[]> | null;
}
