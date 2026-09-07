import type { RespuestaError } from '../tipos/modelos';

const URL_BASE_API: string = import.meta.env.VITE_URL_API ?? 'http://localhost:5080';
const CLAVE_TOKEN_ALMACENADO = 'sb.gestionPagos.token';
const CLAVE_USUARIO_ALMACENADO = 'sb.gestionPagos.usuario';
const CODIGO_NO_AUTORIZADO = 401;
const CODIGO_SIN_CONTENIDO = 204;

/**
 * Error de aplicacion que conserva el mensaje y el detalle de validacion que
 * devuelve la API, para poder mostrarlos al usuario en lenguaje claro.
 */
export class ErrorApi extends Error {
  public readonly codigoEstado: number;
  public readonly errores?: Record<string, string[]> | null;

  constructor(mensaje: string, codigoEstado: number, errores?: Record<string, string[]> | null) {
    super(mensaje);
    this.name = 'ErrorApi';
    this.codigoEstado = codigoEstado;
    this.errores = errores;
  }

  /** Devuelve los mensajes de validacion aplanados, listos para mostrarse. */
  public obtenerDetalles(): string[] {
    if (!this.errores) {
      return [];
    }

    return Object.values(this.errores).flat();
  }
}

export const almacenSesion = {
  obtenerToken: (): string | null => window.localStorage.getItem(CLAVE_TOKEN_ALMACENADO),
  guardarToken: (token: string): void => window.localStorage.setItem(CLAVE_TOKEN_ALMACENADO, token),
  obtenerUsuario: (): string | null => window.localStorage.getItem(CLAVE_USUARIO_ALMACENADO),
  guardarUsuario: (usuario: string): void => window.localStorage.setItem(CLAVE_USUARIO_ALMACENADO, usuario),
  limpiar: (): void => {
    window.localStorage.removeItem(CLAVE_TOKEN_ALMACENADO);
    window.localStorage.removeItem(CLAVE_USUARIO_ALMACENADO);
  },
};

/** Se dispara cuando la API rechaza el token, para que la aplicacion cierre la sesion. */
export const EVENTO_SESION_EXPIRADA = 'sb-sesion-expirada';

function construirEncabezados(conCuerpo: boolean): HeadersInit {
  const encabezados: Record<string, string> = {};
  const token = almacenSesion.obtenerToken();

  if (conCuerpo) {
    encabezados['Content-Type'] = 'application/json';
  }

  if (token) {
    encabezados.Authorization = `Bearer ${token}`;
  }

  return encabezados;
}

async function interpretarError(respuesta: Response): Promise<never> {
  if (respuesta.status === CODIGO_NO_AUTORIZADO) {
    window.dispatchEvent(new CustomEvent(EVENTO_SESION_EXPIRADA));
  }

  let mensaje = `No fue posible completar la operacion (codigo ${respuesta.status}).`;
  let errores: Record<string, string[]> | null | undefined;

  try {
    const cuerpo = (await respuesta.json()) as RespuestaError;
    if (cuerpo?.mensaje) {
      mensaje = cuerpo.mensaje;
    }
    errores = cuerpo?.errores;
  } catch {
    // La respuesta no traia cuerpo JSON: se conserva el mensaje generico.
  }

  throw new ErrorApi(mensaje, respuesta.status, errores);
}

async function ejecutar<TRespuesta>(
  ruta: string,
  metodo: string,
  cuerpo?: unknown,
): Promise<TRespuesta> {
  let respuesta: Response;

  try {
    respuesta = await fetch(`${URL_BASE_API}${ruta}`, {
      method: metodo,
      headers: construirEncabezados(cuerpo !== undefined),
      body: cuerpo === undefined ? undefined : JSON.stringify(cuerpo),
    });
  } catch {
    throw new ErrorApi(
      'No fue posible comunicarse con el servidor. Verifique que la API este en ejecucion.',
      0,
    );
  }

  if (!respuesta.ok) {
    return interpretarError(respuesta);
  }

  if (respuesta.status === CODIGO_SIN_CONTENIDO) {
    return undefined as TRespuesta;
  }

  return (await respuesta.json()) as TRespuesta;
}

/** Construye una cadena de consulta omitiendo los filtros vacios. */
export function construirParametros(filtro: Record<string, unknown>): string {
  const parametros = new URLSearchParams();

  Object.entries(filtro).forEach(([clave, valor]) => {
    if (valor === undefined || valor === null || valor === '') {
      return;
    }
    parametros.append(clave, String(valor));
  });

  const cadena = parametros.toString();
  return cadena.length > 0 ? `?${cadena}` : '';
}

export const clienteHttp = {
  obtener: <TRespuesta>(ruta: string): Promise<TRespuesta> => ejecutar<TRespuesta>(ruta, 'GET'),
  crear: <TRespuesta>(ruta: string, cuerpo: unknown): Promise<TRespuesta> =>
    ejecutar<TRespuesta>(ruta, 'POST', cuerpo),
  actualizar: <TRespuesta>(ruta: string, cuerpo: unknown): Promise<TRespuesta> =>
    ejecutar<TRespuesta>(ruta, 'PUT', cuerpo),
  eliminar: (ruta: string): Promise<void> => ejecutar<void>(ruta, 'DELETE'),

  /** Descarga un archivo generado por la API conservando su nombre original. */
  descargar: async (ruta: string, nombrePorDefecto: string): Promise<void> => {
    const respuesta = await fetch(`${URL_BASE_API}${ruta}`, {
      method: 'GET',
      headers: construirEncabezados(false),
    });

    if (!respuesta.ok) {
      await interpretarError(respuesta);
      return;
    }

    const contenido = await respuesta.blob();
    const cabeceraNombre = respuesta.headers.get('content-disposition') ?? '';
    const coincidencia = /filename=([^;]+)/.exec(cabeceraNombre);
    const nombreArchivo = coincidencia ? coincidencia[1].trim() : nombrePorDefecto;

    const enlace = document.createElement('a');
    enlace.href = window.URL.createObjectURL(contenido);
    enlace.download = nombreArchivo;
    document.body.appendChild(enlace);
    enlace.click();
    document.body.removeChild(enlace);
    window.URL.revokeObjectURL(enlace.href);
  },
};
