import { clienteHttp, construirParametros } from './clienteHttp';
import type {
  CatalogosEntidades,
  DefinicionTipoEmpleado,
  Empleado,
  EntidadGubernamental,
  FiltroEmpleados,
  FiltroEntidadesGubernamentales,
  FiltroReporteSemanal,
  ReporteSemanal,
  RespuestaInicioSesion,
  ResultadoPaginado,
  SolicitudEmpleado,
  SolicitudEntidadGubernamental,
  SolicitudUsuario,
  Usuario,
} from '../tipos/modelos';

const RUTA_AUTENTICACION = '/api/autenticacion';
const RUTA_EMPLEADOS = '/api/empleados';
const RUTA_TIPOS_EMPLEADO = '/api/tipos-empleado';
const RUTA_REPORTES = '/api/reportes';
const RUTA_ENTIDADES = '/api/entidades-gubernamentales';
const RUTA_USUARIOS = '/api/usuarios';
const NOMBRE_ARCHIVO_REPORTE = 'reporte-semanal-pagos.csv';

export const servicioAutenticacion = {
  iniciarSesion: (nombreUsuario: string, contrasena: string): Promise<RespuestaInicioSesion> =>
    clienteHttp.crear<RespuestaInicioSesion>(`${RUTA_AUTENTICACION}/iniciar-sesion`, {
      nombreUsuario,
      contrasena,
    }),
};

export const servicioTiposEmpleado = {
  listar: (): Promise<DefinicionTipoEmpleado[]> =>
    clienteHttp.obtener<DefinicionTipoEmpleado[]>(RUTA_TIPOS_EMPLEADO),
};

export const servicioEmpleados = {
  listar: (filtro: FiltroEmpleados): Promise<ResultadoPaginado<Empleado>> =>
    clienteHttp.obtener<ResultadoPaginado<Empleado>>(
      `${RUTA_EMPLEADOS}${construirParametros({ ...filtro })}`,
    ),

  obtenerPorId: (identificador: number): Promise<Empleado> =>
    clienteHttp.obtener<Empleado>(`${RUTA_EMPLEADOS}/${identificador}`),

  listarDepartamentos: (): Promise<string[]> =>
    clienteHttp.obtener<string[]>(`${RUTA_EMPLEADOS}/departamentos`),

  crear: (solicitud: SolicitudEmpleado): Promise<Empleado> =>
    clienteHttp.crear<Empleado>(RUTA_EMPLEADOS, solicitud),

  actualizar: (identificador: number, solicitud: SolicitudEmpleado): Promise<Empleado> =>
    clienteHttp.actualizar<Empleado>(`${RUTA_EMPLEADOS}/${identificador}`, solicitud),

  eliminar: (identificador: number): Promise<void> =>
    clienteHttp.eliminar(`${RUTA_EMPLEADOS}/${identificador}`),
};

export const servicioReportes = {
  generarSemanal: (filtro: FiltroReporteSemanal): Promise<ReporteSemanal> =>
    clienteHttp.obtener<ReporteSemanal>(
      `${RUTA_REPORTES}/semanal${construirParametros({ ...filtro })}`,
    ),

  exportarSemanal: (filtro: FiltroReporteSemanal): Promise<void> =>
    clienteHttp.descargar(
      `${RUTA_REPORTES}/semanal/exportar${construirParametros({ ...filtro })}`,
      NOMBRE_ARCHIVO_REPORTE,
    ),
};

export const servicioEntidadesGubernamentales = {
  listar: (
    filtro: FiltroEntidadesGubernamentales,
  ): Promise<ResultadoPaginado<EntidadGubernamental>> =>
    clienteHttp.obtener<ResultadoPaginado<EntidadGubernamental>>(
      `${RUTA_ENTIDADES}${construirParametros({ ...filtro })}`,
    ),

  obtenerCatalogos: (): Promise<CatalogosEntidades> =>
    clienteHttp.obtener<CatalogosEntidades>(`${RUTA_ENTIDADES}/catalogos`),

  crear: (solicitud: SolicitudEntidadGubernamental): Promise<EntidadGubernamental> =>
    clienteHttp.crear<EntidadGubernamental>(RUTA_ENTIDADES, solicitud),

  actualizar: (
    identificador: number,
    solicitud: SolicitudEntidadGubernamental,
  ): Promise<EntidadGubernamental> =>
    clienteHttp.actualizar<EntidadGubernamental>(`${RUTA_ENTIDADES}/${identificador}`, solicitud),

  eliminar: (identificador: number): Promise<void> =>
    clienteHttp.eliminar(`${RUTA_ENTIDADES}/${identificador}`),
};

export const servicioUsuarios = {
  listar: (): Promise<Usuario[]> => clienteHttp.obtener<Usuario[]>(RUTA_USUARIOS),

  crear: (solicitud: SolicitudUsuario): Promise<Usuario> =>
    clienteHttp.crear<Usuario>(RUTA_USUARIOS, solicitud),

  actualizar: (identificador: number, solicitud: SolicitudUsuario): Promise<Usuario> =>
    clienteHttp.actualizar<Usuario>(`${RUTA_USUARIOS}/${identificador}`, solicitud),

  eliminar: (identificador: number): Promise<void> =>
    clienteHttp.eliminar(`${RUTA_USUARIOS}/${identificador}`),
};
