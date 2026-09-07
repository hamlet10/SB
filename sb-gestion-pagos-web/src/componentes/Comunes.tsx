import type { ChangeEvent, ReactNode } from 'react';
import { ErrorApi } from '../api/clienteHttp';

const LOCALIZACION_MONEDA = 'es-DO';
const CODIGO_MONEDA = 'DOP';

/** Da formato monetario dominicano a un monto. */
export function formatearMoneda(monto: number): string {
  return new Intl.NumberFormat(LOCALIZACION_MONEDA, {
    style: 'currency',
    currency: CODIGO_MONEDA,
    minimumFractionDigits: 2,
  }).format(monto);
}

/** Da formato de fecha corta a una marca de tiempo devuelta por la API. */
export function formatearFecha(valor: string | null): string {
  if (!valor) {
    return 'Sin registro';
  }

  return new Date(valor).toLocaleDateString(LOCALIZACION_MONEDA, {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
  });
}

export function Tarjeta({
  titulo,
  descripcion,
  acciones,
  children,
}: {
  titulo?: string;
  descripcion?: string;
  acciones?: ReactNode;
  children: ReactNode;
}) {
  return (
    <section className="tarjeta">
      {(titulo || acciones) && (
        <header className="tarjeta__encabezado">
          <div>
            {titulo && <h2 className="tarjeta__titulo">{titulo}</h2>}
            {descripcion && <p className="tarjeta__descripcion">{descripcion}</p>}
          </div>
          {acciones && <div className="grupo-botones">{acciones}</div>}
        </header>
      )}
      {children}
    </section>
  );
}

export function CampoTexto({
  etiqueta,
  valor,
  alCambiar,
  tipo = 'text',
  requerido = false,
  ayuda,
  error,
  deshabilitado = false,
  marcador,
}: {
  etiqueta: string;
  valor: string;
  alCambiar: (valor: string) => void;
  tipo?: string;
  requerido?: boolean;
  ayuda?: string;
  error?: string;
  deshabilitado?: boolean;
  marcador?: string;
}) {
  return (
    <label className="campo">
      <span className="campo__etiqueta">
        {etiqueta}
        {requerido && <span className="campo__requerido">*</span>}
      </span>
      <input
        className={`campo__control${error ? ' campo__control--invalido' : ''}`}
        type={tipo}
        value={valor}
        placeholder={marcador}
        disabled={deshabilitado}
        onChange={(evento: ChangeEvent<HTMLInputElement>) => alCambiar(evento.target.value)}
      />
      {ayuda && !error && <span className="campo__ayuda">{ayuda}</span>}
      {error && <span className="campo__error">{error}</span>}
    </label>
  );
}

export function CampoNumero({
  etiqueta,
  valor,
  alCambiar,
  requerido = false,
  ayuda,
  error,
  minimo,
  maximo,
  paso = 'any',
}: {
  etiqueta: string;
  valor: string;
  alCambiar: (valor: string) => void;
  requerido?: boolean;
  ayuda?: string;
  error?: string;
  minimo?: number;
  maximo?: number | null;
  paso?: string;
}) {
  return (
    <label className="campo">
      <span className="campo__etiqueta">
        {etiqueta}
        {requerido && <span className="campo__requerido">*</span>}
      </span>
      <input
        className={`campo__control${error ? ' campo__control--invalido' : ''}`}
        type="number"
        inputMode="decimal"
        step={paso}
        min={minimo}
        max={maximo ?? undefined}
        value={valor}
        onChange={(evento: ChangeEvent<HTMLInputElement>) => alCambiar(evento.target.value)}
      />
      {ayuda && !error && <span className="campo__ayuda">{ayuda}</span>}
      {error && <span className="campo__error">{error}</span>}
    </label>
  );
}

export function CampoSeleccion({
  etiqueta,
  valor,
  alCambiar,
  opciones,
  textoVacio,
  requerido = false,
  ayuda,
  error,
  deshabilitado = false,
}: {
  etiqueta: string;
  valor: string;
  alCambiar: (valor: string) => void;
  opciones: { valor: string; texto: string }[];
  textoVacio?: string;
  requerido?: boolean;
  ayuda?: string;
  error?: string;
  deshabilitado?: boolean;
}) {
  return (
    <label className="campo">
      <span className="campo__etiqueta">
        {etiqueta}
        {requerido && <span className="campo__requerido">*</span>}
      </span>
      <select
        className={`campo__control${error ? ' campo__control--invalido' : ''}`}
        value={valor}
        disabled={deshabilitado}
        onChange={(evento) => alCambiar(evento.target.value)}
      >
        {textoVacio !== undefined && <option value="">{textoVacio}</option>}
        {opciones.map((opcion) => (
          <option key={opcion.valor} value={opcion.valor}>
            {opcion.texto}
          </option>
        ))}
      </select>
      {ayuda && !error && <span className="campo__ayuda">{ayuda}</span>}
      {error && <span className="campo__error">{error}</span>}
    </label>
  );
}

export function Mensaje({
  tipo,
  texto,
  detalles,
}: {
  tipo: 'error' | 'exito' | 'informativo';
  texto: string;
  detalles?: string[];
}) {
  return (
    <div className={`mensaje mensaje--${tipo}`} role={tipo === 'error' ? 'alert' : 'status'}>
      {texto}
      {detalles && detalles.length > 0 && (
        <ul className="mensaje__lista">
          {detalles.map((detalle) => (
            <li key={detalle}>{detalle}</li>
          ))}
        </ul>
      )}
    </div>
  );
}

export function EtiquetaEstado({ estado }: { estado: string }) {
  const modificador = estado === 'Activo' ? 'activo' : 'inactivo';
  return <span className={`etiqueta-estado etiqueta-estado--${modificador}`}>{estado}</span>;
}

export function Cargando({ texto = 'Cargando informacion...' }: { texto?: string }) {
  return <p className="cargando">{texto}</p>;
}

export function VentanaModal({
  titulo,
  descripcion,
  children,
  alCerrar,
}: {
  titulo: string;
  descripcion?: string;
  children: ReactNode;
  alCerrar: () => void;
}) {
  return (
    <div
      className="fondo-modal"
      role="dialog"
      aria-modal="true"
      onClick={(evento) => {
        if (evento.target === evento.currentTarget) {
          alCerrar();
        }
      }}
    >
      <div className="ventana-modal">
        <h2 className="ventana-modal__titulo">{titulo}</h2>
        {descripcion && <p className="ventana-modal__texto">{descripcion}</p>}
        {children}
      </div>
    </div>
  );
}

/** Traduce cualquier error capturado a un texto entendible para el usuario. */
export function describirError(error: unknown): { texto: string; detalles: string[] } {
  if (error instanceof ErrorApi) {
    return { texto: error.message, detalles: error.obtenerDetalles() };
  }

  if (error instanceof Error) {
    return { texto: error.message, detalles: [] };
  }

  return { texto: 'Ocurrio un error inesperado.', detalles: [] };
}
